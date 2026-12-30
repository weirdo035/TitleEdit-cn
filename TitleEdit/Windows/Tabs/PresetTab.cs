using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.ImGuiFileDialog;
using Dalamud.Interface.Utility.Raii;
using Lumina.Excel.Sheets;
using TitleEdit.Data.BGM;
using TitleEdit.Data.Character;
using TitleEdit.Data.Lobby;
using TitleEdit.Data.Persistence;
using TitleEdit.Utility;

namespace TitleEdit.Windows.Tabs
{
    //TODO: split this class a bit
    internal class PresetTab : AbstractTab
    {
        public override string Title => "预设";

        private PresetModel preset = new();
        private string currentPreset = "";
        private bool makingNewPreset = false;
        private bool liveEditing = false;
        private LocationType liveEditingLocationType;

        private readonly Dictionary<uint, (string, uint)> mounts;
        private readonly Dictionary<byte, (string, uint)> weathers;

        private readonly FileDialogManager fileDialogManager = new();

        public PresetTab()
        {
            mounts = Services.DataManager.GetExcelSheet<Mount>()!.ToDictionary(mount => mount.RowId, mount =>
            {
                if (mount.RowId == 0)
                {
                    return ("无", (uint)0);
                }

                return (string.Join(" ", mount.Singular.ExtractText().Split().Select(part =>
                {
                    if (part.Length > 0)
                    {
                        return part[0].ToString().ToUpper() + part.Substring(1);
                    }

                    return part;
                })), mount.Icon);
            });

            weathers = Services.DataManager.GetExcelSheet<Weather>()!.ToDictionary(weather => (byte)weather.RowId, weather => ($"{weather.RowId} - {(weather.Name.IsEmpty ? "Unknown" : weather.Name.ToString())}", (uint)weather.Icon));
        }

        public override void Draw()
        {
            base.Draw();
            fileDialogManager.Draw();
            DrawPresetListControls();
            ImGui.Separator();
            DrawPresetControls();
            DrawPresetActions();
        }

        private string GetPresetEntryName(PresetModel preset)
        {
            var prefix = preset.LocationModel.LocationType switch
            {
                LocationType.CharacterSelect => "C",
                LocationType.TitleScreen => "T",
                _ => "?"
            };
            return $"[{prefix}] {preset.Name}";
        }

        private void DrawPresetListControls()
        {
            string currentPresetName;
            if (makingNewPreset)
            {
                currentPresetName = "Unsaved preset";
                ImGui.PushStyleColor(ImGuiCol.Text, GuiUtils.WarningColor);
            }
            else if (currentPreset == "")
            {
                currentPresetName = "";
            }
            else
            {
                currentPresetName = GetPresetEntryName(Services.PresetService.Presets.GetValueOrDefault(currentPreset));
            }

            bool stylePopped = false;

            GuiUtils.FilterCombo($"##presetCombo", currentPresetName, () =>
            {
                if (makingNewPreset)
                {
                    ImGui.PopStyleColor();
                    stylePopped = true;
                }

                foreach (var entry in Services.PresetService.EditablePresetEnumerator)
                {
                    using var id = ImRaii.PushId(entry.Key);
                    if (GuiUtils.FilterSelectable(GetPresetEntryName(entry.Value), entry.Key == currentPreset))
                    {
                        SelectPreset(entry.Key);
                        return true;
                    }

                    GuiUtils.DrawPresetTooltip(entry.Key);
                }

                return false;
            });
            if (makingNewPreset && !stylePopped)
            {
                ImGui.PopStyleColor();
            }

            ImGui.SameLine();
            using (ImRaii.Disabled(Services.ObjectTable.LocalPlayer == null || makingNewPreset))
            {
                if (ImGuiComponents.IconButton($"##NewPreset", FontAwesomeIcon.Plus))
                {
                    NewPreset();
                }
            }

            GuiUtils.HoverTooltip("新建预设", ImGuiHoveredFlags.AllowWhenDisabled);
            ImGui.SameLine();
            using (ImRaii.Disabled(makingNewPreset || currentPreset == ""))
            {
                if (ImGuiComponents.IconButton($"##Duplicate", FontAwesomeIcon.Copy))
                {
                    DuplicatePreset(currentPreset);
                }

                using (ImRaii.Enabled())
                    GuiUtils.HoverTooltip("复制预设");
                if (ImGui.Button($"导出到剪贴板"))
                {
                    try
                    {
                        ImGui.SetClipboardText(Services.PresetService.ExportText(currentPreset!));
                    }
                    catch (Exception ex)
                    {
                        SetupError(ex);
                    }
                }

                ImGui.SameLine();
                if (ImGui.Button($"导出到文件"))
                {
                    fileDialogManager.SaveFileDialog($"Export preset", ".json", preset.FileName, ".json", ExportPreset, Services.ConfigurationService.LastExportLocation, true);
                }
            }

            if (ImGui.Button($"从剪贴板导入"))
            {
                try
                {
                    SelectPreset(Services.PresetService.ImportText(ImGui.GetClipboardText()));
                    SetupImportSuccess();
                }
                catch (Exception ex)
                {
                    SetupError(ex);
                }
            }

            ImGui.SameLine();
            if (ImGui.Button($"从文件导入"))
            {
                fileDialogManager.OpenFileDialog($"Import preset", ".json", ImportPreset, 1, Services.ConfigurationService.LastImportLocation, true);
            }
        }

        private void DrawPresetControls()
        {
            var buttonPosX = ImGui.GetWindowContentRegionMin().X + (ImGui.CalcTextSize("角色状态")).X + (16 * ImGui.GetFontSize()) + ImGui.GetStyle().ItemInnerSpacing.X + ImGui.GetStyle().ItemSpacing.X;

            using var disabled = ImRaii.Disabled(!makingNewPreset && currentPreset == "");
            // Preset metadata
            ImGui.InputText($"名称", ref preset.Name, 256);
            ImGui.InputText($"作者", ref preset.Author, 256);
            using (ImRaii.Disabled(liveEditing))
            {
                GuiUtils.Combo($"预设类型", ref preset.LocationModel.LocationType);
            }

            // World stuff
            // Zone
            if (Services.DataManager.GetExcelSheet<TerritoryType>().TryGetRow(preset.LocationModel.TerritoryTypeId, out var territory))
            {
                ImGui.TextUnformatted($"区域：{territory.RowId} - {territory.PlaceNameRegion.Value.Name} > {territory.PlaceName.Value.Name}");
            }
            else
            {
                ImGui.TextUnformatted($"区域：未知");
            }

            if (Services.ObjectTable.LocalPlayer != null)
            {
                ImGui.SameLine();
                ImGui.SetCursorPosX(buttonPosX);
                if (ImGui.Button($"应用当前##Zone"))
                {
                    LoadCurrentTerritory();
                }

                if (Services.DataManager.GetExcelSheet<TerritoryType>().TryGetRow(Services.ClientState.TerritoryType, out var currentTerritory))
                {
                    GuiUtils.HoverTooltip($"当前区域：{currentTerritory.RowId} - {currentTerritory.PlaceNameRegion.Value.Name} > {currentTerritory.PlaceName.Value.Name}");
                }
                else
                {
                    GuiUtils.HoverTooltip($"区域：未知");
                }
            }
#if DEBUG

            if (ImGui.Button($"Save layout##Zone"))
            {
                Services.LocationService.SetLayout(ref preset.LocationModel);
            }
#endif
            // Weather
            GuiUtils.Combo($"天气", weathers[preset.LocationModel.WeatherId].Item1, () =>
            {
                foreach (var rowId in Services.WeatherService.GetWeathers(preset.LocationModel.TerritoryPath))
                {
                    if (weathers.TryGetValue(rowId, out var weather))
                    {
                        using var id = ImRaii.PushId(rowId);
                        if (GuiUtils.FilterIconSelectable(weather.Item1, weather.Item2, rowId == preset.LocationModel.WeatherId))
                        {
                            preset.LocationModel.WeatherId = rowId;
                            UpdateLiveEdit();
                            Services.LobbyService.UpdateLiveEditWeather(liveEditingLocationType);
                            return true;
                        }
                    }
                }

                return false;
            });
            if (Services.ObjectTable.LocalPlayer != null)
            {
                ImGui.SameLine();
                ImGui.SetCursorPosX(buttonPosX);
                if (ImGui.Button($"应用当前##Weather"))
                {
                    preset.LocationModel.WeatherId = Services.WeatherService.WeatherId;
                }

                GuiUtils.HoverTooltip($"当前天气：{weathers[Services.WeatherService.WeatherId].Item1}");
            }

            // Time
            // time is stored as a 2 byte integer with HHMM structure
            var time = (int)preset.LocationModel.TimeOffset / 100 * 60 + preset.LocationModel.TimeOffset % 100;
            if (ImGui.Checkbox($"使用艾欧泽亚时间", ref preset.LocationModel.UseLiveTime) && liveEditing)
            {
                UpdateLiveEdit();
                Services.LobbyService.UpdateLiveEditTime(liveEditingLocationType);
            }

            ImGuiComponents.HelpMarker("Use in-game time instead of a static time value.");

            if (!preset.LocationModel.UseLiveTime)
            {
                if (!liveEditing)
                {
                    if (ImGui.SliderInt($"时间", ref time, 0, 24 * 60 - 1, $"{time / 60:00}:{(time % 60):00}", ImGuiSliderFlags.AlwaysClamp | ImGuiSliderFlags.NoInput))
                    {
                        preset.LocationModel.TimeOffset = (ushort)(time / 60 * 100 + time % 60);
                    }
                }
                else
                {
                    if (ImGui.DragInt($"Time##LiveEdit", ref time, 2, int.MinValue, int.MaxValue, $"{time / 60:00}:{(time % 60):00}", ImGuiSliderFlags.NoInput))
                    {
                        time = (ushort)(Utils.Modulo(time, 24 * 60 - 1));
                        preset.LocationModel.TimeOffset = (ushort)(time / 60 * 100 + time % 60);
                        UpdateLiveEdit();
                        Services.LobbyService.UpdateLiveEditTime(liveEditingLocationType);
                    }
                }
            }

            if (Services.ObjectTable.LocalPlayer != null)
            {
                var currentTime = Services.LocationService.TimeOffset;
                ImGui.SameLine();
                ImGui.SetCursorPosX(buttonPosX);
                if (ImGui.Button($"应用当前##Time"))
                {
                    preset.LocationModel.TimeOffset = (ushort)currentTime;
                }

                GuiUtils.HoverTooltip($"当前时间：{currentTime / 100:00}:{(currentTime % 100):00}");
            }

            // Song
            var bgmId = Services.BgmService.Bgms.ContainsKey(preset.LocationModel.BgmId) ? preset.LocationModel.BgmId : 0;
            GuiUtils.FilterCombo($"歌曲", Services.BgmService.Bgms[bgmId].DisplayName, () =>
            {
                foreach (var entry in Services.BgmService.Bgms)
                {
                    if (entry.Value.Available)
                    {
                        using var id = ImRaii.PushId(entry.Key.ToString());
                        if (GuiUtils.FilterSelectable(entry.Value.DisplayName, entry.Key == bgmId))
                        {
                            preset.LocationModel.BgmId = entry.Key;
                            preset.LocationModel.BgmPath = entry.Value.FilePath;

                            UpdateLiveEdit();
                            Services.LobbyService.UpdateLiveEditBgm(liveEditingLocationType);
                            return true;
                        }

                        DrawBgmTooltip(entry.Value);
                    }
                }

                return false;
            });
            DrawBgmTooltip(Services.BgmService.Bgms[bgmId]);
            if (Services.ObjectTable.LocalPlayer != null)
            {
                ImGui.SameLine();
                ImGui.SetCursorPosX(buttonPosX);
                if (ImGui.Button($"应用当前##BGM"))
                {
                    preset.LocationModel.BgmId = Services.BgmService.CurrentSongId;
                    preset.LocationModel.BgmPath = Services.DataManager.GetExcelSheet<BGM>().TryGetRow((uint)Services.BgmService.CurrentSongId, out var row) ? row.File.ToString() : null;
                }

                if (Services.BgmService.Bgms.TryGetValue(Services.BgmService.CurrentSongId, out var bgm))
                {
                    GuiUtils.HoverTooltip($"当前歌曲：{bgm.DisplayName}");
                }
                else
                {
                    GuiUtils.HoverTooltip($"当前歌曲：未知");
                }
            }

            //Character stuff
            if (preset.LocationModel.LocationType == LocationType.CharacterSelect)
            {
                //Position
                if (!liveEditing)
                {
                    ImGui.InputFloat3($"位置", ref preset.LocationModel.Position);
                }
                else if (ImGui.DragFloat3($"Position##LiveEdit", ref preset.LocationModel.Position, 0.1f))
                {
                    UpdateLiveEdit();
                    Services.LobbyService.UpdateLiveEditCharacterPosition();
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX);
                    if (ImGui.Button($"应用当前##Position"))
                    {
                        preset.LocationModel.Position = Services.ObjectTable.LocalPlayer!.Position;
                    }

                    var pos = Services.ObjectTable.LocalPlayer!.Position;
                    GuiUtils.HoverTooltip($"当前位置：({pos.X:F2}; {pos.Y:F2}; {pos.Z:F2})");
                }

                // Rotation
                if (!liveEditing)
                {
                    GuiUtils.AngleSlider($"Rotation", ref preset.LocationModel.Rotation);
                }
                else if (GuiUtils.AngleDrag($"Rotation##LiveEdit", ref preset.LocationModel.Rotation))
                {
                    UpdateLiveEdit();
                    Services.LobbyService.UpdateLiveEditCharacterRotation();
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX);
                    if (ImGui.Button($"应用当前##Rotation"))
                    {
                        preset.LocationModel.Rotation = Services.ObjectTable.LocalPlayer!.Rotation;
                    }

                    GuiUtils.HoverTooltip($"当前朝向：{Services.ObjectTable.LocalPlayer!.Rotation * Utils.RadToDegreeRatio:F2}");
                }

                // Character MovementMode
                if (GuiUtils.Combo($"角色状态", ref preset.LocationModel.MovementMode))
                {
                    UpdateLiveEdit();
                    Services.LobbyService.UpdateLiveEditCharacterState();
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX); // should in theory Position it the same as it would normally
                    unsafe
                    {
                        var character = (CharacterExpanded*)Services.ObjectTable.LocalPlayer.Address;
                        if (ImGui.Button($"应用当前##moveType"))
                        {
                            preset.LocationModel.MovementMode = character->MovementMode;
                        }

                        GuiUtils.HoverTooltip($"当前模式：{character->MovementMode}");
                    }
                }

                // Mount
                var mountId = mounts.ContainsKey(preset.LocationModel.Mount.MountId) ? preset.LocationModel.Mount.MountId : 0;
                var mountLabel = preset.LocationModel.Mount.LastLocationMount ? "上次使用的坐骑" : mounts[mountId].Item1;
                if (GuiUtils.FilterCombo($"坐骑", mountLabel, () =>
                    {
                        if (GuiUtils.FilterSelectable($"上次使用的坐骑", preset.LocationModel.Mount.LastLocationMount))
                        {
                            preset.LocationModel.Mount = new() { LastLocationMount = true };
                            return true;
                        }

                        GuiUtils.HoverTooltip("角色登出时召唤的坐骑，可以处于未骑乘状态");

                        foreach (var entry in mounts)
                        {
                            if (Services.MountService.Mounts.Contains(entry.Key))
                            {
                                if (GuiUtils.FilterIconSelectable($"{entry.Value.Item1}##{entry.Key}", entry.Value.Item2, !preset.LocationModel.Mount.LastLocationMount && entry.Key == mountId))
                                {
                                    preset.LocationModel.Mount = new()
                                    {
                                        MountId = entry.Key
                                    };
                                    // TODO: fetch chocobo data if chocobo was selected
                                    return true;
                                }
                            }
                        }

                        return false;
                    }))
                {
                    UpdateLiveEdit();
                    Services.LobbyService.UpdateLiveEditCharacterMount();
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX);
                    unsafe
                    {
                        var character = (CharacterExpanded*)Services.ObjectTable.LocalPlayer.Address;
                        if (ImGui.Button($"应用当前##Mount"))
                        {
                            Services.LocationService.SetMount(ref preset.LocationModel, &character->Character);
                        }

                        GuiUtils.HoverTooltip($"当前坐骑：{mounts[character->Character.Mount.MountId].Item1}" + (character->Character.Mount.MountId == 1 ? "\n这也会保存你的陆行鸟装备和颜色" : ""));
                    }
                }

                ImGuiComponents.HelpMarker("You can only select mounts you have unlocked on any of your characters\n如果觉得有遗漏，请尝试登录每个角色");

                // Animation
                if (GuiUtils.DrawAnimationControls($"情感动作", ref preset.LocationModel.Animation, true,
                        () =>
                        {
                            ImGuiComponents.HelpMarker("你只能选择任意角色已解锁的动作\n如果觉得有遗漏，请尝试登录每个角色");
                            if (Services.ObjectTable.LocalPlayer == null) return;
                            ImGui.SameLine();
                            ImGui.SetCursorPosX(buttonPosX);
                            if (ImGui.Button($"应用当前##Emote"))
                            {
                                preset.LocationModel.Animation = Services.EmoteService.GetCurrentAnimation();
                            }

                            GuiUtils.HoverTooltip(() =>
                            {
                                var animation = Services.EmoteService.GetCurrentAnimation(true);
                                var message = $"当前表情状态：{animation.AnimationType.ToText()}";
                                if (animation.EmoteId != 0 && Services.DataManager.Excel.GetSheet<Emote>().TryGetRow(animation.EmoteId, out var emote))
                                    message += $"\nEmote: {emote.Name}";
                                if (Services.EmoteService.GetPoseType(animation) != null)
                                    message += $"\n姿势：{GuiUtils.PoseLabel(animation.CPose)}";
                                ImGui.Text(message);
                            });
                        }
                    ))
                {
                    UpdateLiveEdit();
                    Services.LobbyService.UpdateLiveEditCharacterAnimation();
                }

                //Setting overrides
                if (GuiUtils.Combo($"镜头跟随模式覆盖", ref preset.CameraFollowMode))
                {
                    UpdateLiveEdit();
                }
            }
            else if (preset.LocationModel.LocationType == LocationType.TitleScreen)
            {
                //Position
                if (!liveEditing)
                {
                    ImGui.InputFloat3($"镜头位置", ref preset.LocationModel.CameraPosition);
                }
                else if (ImGui.DragFloat3($"Camera Position##LiveEdit", ref preset.LocationModel.CameraPosition, 0.1f))
                {
                    UpdateLiveEdit();
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX);
                    unsafe
                    {
                        if (ImGui.Button($"应用当前##Camera Position"))
                        {
                            preset.LocationModel.CameraPosition = Services.CameraService.CurrentCamera->Camera.SceneCamera.Position;
                        }

                        var pos = Services.CameraService.CurrentCamera->Camera.SceneCamera.Position;
                        GuiUtils.HoverTooltip($"当前镜头位置：({pos.X:F2}; {pos.Y:F2}; {pos.Z:F2}) ");
                    }
                }

                if (!liveEditing)
                {
                    GuiUtils.AngleSlider($"偏航", ref preset.LocationModel.Yaw);
                    GuiUtils.AngleSlider($"俯仰", ref preset.LocationModel.Pitch);
                    GuiUtils.AngleSlider($"翻滚", ref preset.LocationModel.Roll);
                }
                else
                {
                    if (GuiUtils.AngleDrag($"偏航", ref preset.LocationModel.Yaw))
                    {
                        UpdateLiveEdit();
                    }

                    if (GuiUtils.AngleDrag($"俯仰", ref preset.LocationModel.Pitch))
                    {
                        UpdateLiveEdit();
                    }

                    if (GuiUtils.AngleDrag($"翻滚", ref preset.LocationModel.Roll))
                    {
                        UpdateLiveEdit();
                    }
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX);
                    unsafe
                    {
                        var (yaw, pitch) = Utils.GetAnglesFromVector(Services.CameraService.CurrentCamera->Camera.SceneCamera.LookAtVector - Services.CameraService.CurrentCamera->Camera.SceneCamera.Position);

                        if (ImGui.Button($"应用当前##Camera Orientation"))
                        {
                            preset.LocationModel.Yaw = yaw;
                            preset.LocationModel.Pitch = pitch;
                            preset.LocationModel.Roll = Services.CameraService.CurrentCamera->Roll;
                        }

                        GuiUtils.HoverTooltip($"当前镜头朝向：({yaw * Utils.RadToDegreeRatio:F2}; {pitch * Utils.RadToDegreeRatio:F2}; {Services.CameraService.CurrentCamera->Roll * Utils.RadToDegreeRatio:F2}");
                    }
                }

                if (ImGui.SliderFloat($"视野（FOV）", ref preset.LocationModel.Fov, 0.01f, 3f))
                {
                    UpdateLiveEdit();
                }

                if (Services.ObjectTable.LocalPlayer != null)
                {
                    ImGui.SameLine();
                    ImGui.SetCursorPosX(buttonPosX);
                    unsafe
                    {
                        if (ImGui.Button($"应用当前##FOV"))
                        {
                            preset.LocationModel.Fov = Services.CameraService.CurrentCamera->Camera.SceneCamera.RenderCamera->FoV;
                        }

                        GuiUtils.HoverTooltip($"当前镜头视野：{Services.CameraService.CurrentCamera->Camera.SceneCamera.RenderCamera->FoV:F2}");
                    }
                }

                if (GuiUtils.Combo($"标志", ref preset.LocationModel.TitleScreenLogo))
                {
                    UpdateLiveEdit();
                    if (liveEditing)
                    {
                        Services.LobbyService.ReloadTitleScreenUi();
                    }
                }

                if (GuiUtils.DrawUiColorPicker("菜单颜色", ref preset.LocationModel.UiColor))
                {
                    UpdateLiveEdit();
                    if (liveEditing)
                    {
                        Services.LobbyService.RecolorTitleScreenUi();
                    }
                }

                if (GuiUtils.Combo($"标题画面影片", ref preset.LocationModel.TitleScreenMovie))
                {
                    UpdateLiveEdit();
                }

                ImGuiComponents.HelpMarker("定义在标题画面闲置 60 秒时播放的过场动画");
            }

            using (var color = ImRaii.PushColor(ImGuiCol.Text, GuiUtils.WarningColor))
            {
                if (ImGui.Checkbox($"实验性：保存世界场景布局", ref preset.LocationModel.SaveLayout))
                {
                    UpdateLiveEdit();
                    LiveEditReloadScene();
                }

                color.Pop();

                ImGuiComponents.HelpMarker("实验性功能：保存世界场景布局（例如推进主线任务时发生的变化）。\n在野外效果尚可，但在副本中经常出现问题。\n这还会根据所在区域不同，使预设文件大小增加约 50KB");
                color.Push(ImGuiCol.Text, GuiUtils.WarningColor);
                if (preset.LocationModel.SaveLayout)
                {
                    if (ImGui.Checkbox($"实验性：保存世界场景布局特效对象", ref preset.LocationModel.UseVfx))
                    {
                        UpdateLiveEdit();
                        LiveEditReloadScene();
                    }

                    color.Pop();
                    ImGuiComponents.HelpMarker("The game often leaves \'dead\' vfx objects that will play on load that will play on load.\nUnchecking this option should help with this specific issue.");
                    color.Push(ImGuiCol.Text, GuiUtils.WarningColor);
                    if (ImGui.Checkbox($"实验性：保存房屋布局", ref preset.LocationModel.SaveHousing))
                    {
                        UpdateLiveEdit();
                        LiveEditReloadScene();
                    }

                    if (preset.LocationModel.Active?.Count == 0)
                    {
                        ImGui.TextWrapped("此预设尚未收集场景布局数据，你需要前往该预设对应区域，并点击区域名称旁的“应用当前”");
                    }
                }
            }

            if (ImGui.Checkbox($"保存节日装饰", ref preset.LocationModel.SaveFestivals))
            {
                UpdateLiveEdit();
                LiveEditReloadScene();
            }

            ImGuiComponents.HelpMarker("节日为活动装饰物");

            ImGui.TextUnformatted($"预设文件：{preset.FileName}");
            using (var color = ImRaii.PushColor(ImGuiCol.Text, GuiUtils.WarningColor))
            {
                if (liveEditing)
                {
                    ImGui.TextUnformatted($"已启用实时编辑模式！");
                }
            }
        }

        public void DrawPresetActions()
        {
            using var buttonsDisabled = ImRaii.Disabled(!makingNewPreset && currentPreset == "");
            if (ImGui.Button($"保存"))
            {
                try
                {
                    if (!preset.LocationModel.SaveLayout)
                    {
                        preset.LocationModel.Active = [];
                        preset.LocationModel.Inactive = [];
                        preset.LocationModel.VfxTriggerIndexes = [];
                    }

                    if (preset.LocationModel is not { SaveLayout: true, SaveHousing: true })
                    {
                        preset.LocationModel.Furniture = null;
                        preset.LocationModel.Plots = null;
                        preset.LocationModel.Estate = null;
                    }

                    currentPreset = Services.PresetService.Save(preset);
                    makingNewPreset = false;
                    preset = Services.PresetService.Presets[currentPreset];
                }
                catch (Exception ex)
                {
                    SetupError(ex);
                }
            }

            ImGui.SameLine();
            using (var disabled = ImRaii.Disabled(
                       (preset.LocationModel.LocationType == LocationType.TitleScreen && !Services.LobbyService.CanReloadTitleScreen) ||
                       (preset.LocationModel.LocationType == LocationType.CharacterSelect && Services.LobbyService.CurrentLobbyMap != GameLobbyType.CharaSelect)))
            {
                if (!liveEditing)
                {
                    if (ImGui.Button($"实时编辑"))
                    {
                        Services.LobbyService.StartLiveEdit(preset);
                        liveEditing = true;
                        liveEditingLocationType = preset.LocationModel.LocationType;
                    }

                    if (disabled.Count != 0 && buttonsDisabled.Count == 0)
                    {
                        using (ImRaii.Enabled())
                            GuiUtils.HoverTooltip($"仅在标题画面或角色选择画面生效，具体取决于所选预设", ImGuiHoveredFlags.AllowWhenDisabled);
                    }
                }
            }

            if (liveEditing && ImGui.Button($"停止实时编辑"))
            {
                StopLiveEdit();
            }

            ImGui.SameLine();
            if (makingNewPreset)
            {
                if (ImGui.Button($"取消"))
                {
                    ClearPreset();
                }
            }
            else
            {
                if (ImGui.Button($"删除"))
                {
                    SetupDeleteConfirmation();
                }
            }
        }

        public void ExportPreset(bool confirmed, string path)
        {
            if (confirmed && currentPreset != null)
            {
                try
                {
                    Services.PresetService.Export(currentPreset, path);
                }
                catch (Exception ex)
                {
                    SetupError(ex);
                }

                Services.ConfigurationService.LastExportLocation = Path.GetDirectoryName(path);
                Services.ConfigurationService.Save();
            }
        }

        public void ImportPreset(bool confirmed, List<string> path)
        {
            if (confirmed && currentPreset != null && path.Count == 1)
            {
                try
                {
                    SelectPreset(Services.PresetService.Import(path[0]));
                    SetupImportSuccess();
                }
                catch (Exception ex)
                {
                    SetupError(ex);
                }

                Services.ConfigurationService.LastImportLocation = Path.GetDirectoryName(path[0]);
                Services.ConfigurationService.Save();
            }
        }

        public void SelectPreset(string presetFileName)
        {
            if (Services.PresetService.Presets.TryGetValue(presetFileName, out var presetModel))
            {
                preset = presetModel;
                currentPreset = presetFileName;
                makingNewPreset = false;
                StopLiveEdit();
            }
        }

        public void ClearPreset()
        {
            preset = new();
            makingNewPreset = false;
            currentPreset = "";
            StopLiveEdit();
        }

        public void DuplicatePreset(string presetFileName)
        {
            if (Services.PresetService.Presets.TryGetValue(presetFileName, out var presetModel))
            {
                preset = presetModel;
                makingNewPreset = true;
                currentPreset = "";
                preset.FileName = "";
            }

            StopLiveEdit();
        }

        public void NewPreset()
        {
            makingNewPreset = true;
            currentPreset = "";
            preset = new();
            preset.Author = Services.ConfigurationService.UseCharacterNameAsAuthor ? Services.PlayerState.CharacterName : Services.ConfigurationService.DefaultAuthorName;
            preset.LocationModel.LocationType = LocationType.TitleScreen;
            LoadCurrentTerritory();
            preset.LocationModel.WeatherId = Services.WeatherService.WeatherId;
            preset.LocationModel.TimeOffset = Services.LocationService.TimeOffset;
            preset.LocationModel.BgmId = Services.BgmService.CurrentSongId;
            preset.LocationModel.BgmPath = Services.DataManager.GetExcelSheet<BGM>().TryGetRow((uint)Services.BgmService.CurrentSongId, out var row) ? row.File.ToString() : null;
            preset.LocationModel.Position = Services.ObjectTable.LocalPlayer!.Position;
            preset.LocationModel.Rotation = Services.ObjectTable.LocalPlayer!.Rotation;
            preset.LocationModel.TitleScreenLogo = TitleScreenLogo.Dawntrail;
            preset.LocationModel.Animation = Services.EmoteService.GetCurrentAnimation();
            unsafe
            {
                preset.LocationModel.Fov = Services.CameraService.CurrentCamera->Camera.SceneCamera.RenderCamera->FoV;
                var character = (CharacterExpanded*)Services.ObjectTable.LocalPlayer!.Address;
                preset.LocationModel.MovementMode = character->MovementMode;
                Services.LocationService.SetMount(ref preset.LocationModel, &character->Character);

                preset.LocationModel.CameraPosition = Services.CameraService.CurrentCamera->Camera.SceneCamera.Position;
                var (yaw, pitch) = Utils.GetAnglesFromVector(Services.CameraService.CurrentCamera->Camera.SceneCamera.LookAtVector - Services.CameraService.CurrentCamera->Camera.SceneCamera.Position);
                preset.LocationModel.Yaw = yaw;
                preset.LocationModel.Pitch = pitch;
                preset.LocationModel.Roll = Services.CameraService.CurrentCamera->Roll;
            }

            StopLiveEdit();
        }

        private void LoadCurrentTerritory()
        {
            preset.LocationModel.TerritoryPath = Services.LocationService.TerritoryPath!;
            preset.LocationModel.TerritoryTypeId = Services.ClientState.TerritoryType;
            preset.LocationModel.LayoutTerritoryTypeId = Services.LayoutService.LayoutTerritoryId;
            preset.LocationModel.LayoutLayerFilterKey = Services.LayoutService.LayoutLayerFilterKey;

            Services.LocationService.SetLayout(ref preset.LocationModel);
            var weathers = Services.WeatherService.GetWeathers(preset.LocationModel.TerritoryPath);
            if (!weathers.Contains(preset.LocationModel.WeatherId))
            {
                preset.LocationModel.WeatherId = weathers.FirstOrDefault((byte)2);
            }

            Services.HousingService.SetHousing(ref preset.LocationModel);
        }


        //yoinked from https://github.com/lmcintyre/TitleEditPlugin/blob/main/TitleEdit/TitleEditPlugin.cs
        private void DrawBgmTooltip(BgmInfo bgm)
        {
            GuiUtils.HoverTooltip(() =>
            {
                ImGui.PushTextWrapPos(GuiUtils.GuiScale(400f));
                ImGui.TextColored(new Vector4(0, 1, 0, 1), "歌曲信息");
                ImGui.TextWrapped($"标题：{bgm.Title}");
                ImGui.TextWrapped(string.IsNullOrEmpty(bgm.Location) ? "位置：未知" : $"位置：{bgm.Location}");
                if (!string.IsNullOrEmpty(bgm.AdditionalInfo))
                    ImGui.TextWrapped($"信息：{bgm.AdditionalInfo}");
                ImGui.TextUnformatted($"文件路径：{bgm.FilePath}");
                ImGui.PopTextWrapPos();
            });
        }

        private void SetupDeleteConfirmation() => SetupModal("Delete a preset", DrawDeleteConfirmation);

        private void DrawDeleteConfirmation()
        {
            ImGui.TextUnformatted("确定要删除该预设吗？此操作无法恢复。");
            if (ImGui.Button("是"))
            {
                CloseModal();
                try
                {
                    Services.PresetService.Delete(currentPreset!);
                    ClearPreset();
                }
                catch (Exception ex)
                {
                    SetupError(ex);
                }
            }

            ImGui.SameLine();
            if (ImGui.Button("否")) CloseModal();
        }

        private void SetupImportSuccess() => SetupModal("Success", DrawImportSuccess);

        private void DrawImportSuccess()
        {
            ImGui.TextUnformatted($"成功导入 \"{preset.Name}\"");
            if (ImGui.Button("确定")) CloseModal();
        }

        private void StopLiveEdit()
        {
            if (liveEditing)
            {
                liveEditing = false;
                Services.LobbyService.StopLiveEdit(liveEditingLocationType);
            }
        }

        private void UpdateLiveEdit()
        {
            if (liveEditing)
            {
                Services.LobbyService.UpdateLiveEditPreset(preset);
            }
        }

        private void LiveEditReloadScene()
        {
            if (liveEditing)
            {
                if (liveEditingLocationType == LocationType.TitleScreen)
                {
                    Services.LobbyService.ReloadTitleScreen();
                }
                else if (liveEditingLocationType == LocationType.CharacterSelect)
                {
                    Services.LobbyService.ReloadCharacterSelect();
                }
            }
        }
    }
}