using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using Dalamud.Bindings.ImGui;
using System;
using System.Numerics;
using TitleEdit.Data.Persistence;
using TitleEdit.Utility;

namespace TitleEdit.Windows;

public class MainWindow : Window, IDisposable
{
    // We give this window a hidden ID using ##
    // So that the user will see "My Amazing Window" as window title,
    // but for ImGui the ID is "My Amazing Window##With a hidden ID"
    public MainWindow()
        : base("My Amazing Debug Window##TitleScreen",
            ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
    }

    private float test1 = 0;
    private float test2 = 0;
    private AnimationModel animationModel;

    public void Dispose()
    {
    }

    public override void Draw()
    {
        unsafe
        {
            ImGui.TextUnformatted($"当前角色 {Services.PlayerState.ContentId:X16}");
            ImGui.TextUnformatted(
                $"Selected character {(IntPtr)Services.LobbyService.CurrentCharacter:X16} - {Services.LobbyService.CurrentContentId:X16}");
            ImGui.TextUnformatted($"当前天气 {Services.WeatherService.WeatherId}");
            ImGui.TextUnformatted($"当前大厅地图 {Services.LobbyService.CurrentLobbyMap}");
            var location = Services.LocationService.GetLocationModel(Services.PlayerState.ContentId);
            ImGui.TextUnformatted(
                $"Current layout {location.Active.Count} {location.Inactive.Count} {location.VfxTriggerIndexes.Count}");
            //ImGui.TextUnformatted($"Current layout2 {Services.LocationService.Active.Count} {Services.LocationService.Inactive.Count} {Services.LocationService.VfxTriggerIndexes.Count}");
            //ImGui.TextUnformatted($"Current layout3 {location.Active.All(Services.LocationService.Active.Contains)} {location.Inactive.All(Services.LocationService.Inactive.Contains)} {location.VfxTriggerIndexes.Keys.Count == Services.LocationService.VfxTriggerIndexes.Keys.Count && location.VfxTriggerIndexes.Keys.All(k => Services.LocationService.VfxTriggerIndexes.ContainsKey(k) && object.Equals(location.VfxTriggerIndexes[k], Services.LocationService.VfxTriggerIndexes[k]))}");
            ImGui.TextUnformatted($"当前歌曲 {Services.BgmService.CurrentSongId}");
            ImGui.TextUnformatted($"当前大厅音乐索引 {Services.LobbyService.LobbyInfo->CurrentLobbyMusicIndex}");
            ImGui.TextUnformatted($"当前坐骑ID {location.Mount.MountId}");
            ImGui.TextUnformatted($"更新时间 {Services.LayoutService.UpdateTime}");
            ImGui.SliderAngle($"test", ref test1, -360, 360);
            ImGui.TextUnformatted($"归一化 {Utils.NormalizeAngle(test1) * Utils.RadToDegreeRatio}");
            ImGui.SliderFloat($"测试归一化", ref test2, -720, 720);
            ImGui.TextUnformatted(
                $"Normalized {Utils.NormalizeAngle((float)(test2 * Utils.DegreeToRadRatio)) * Utils.RadToDegreeRatio}");
            ImGui.TextUnformatted($"时间：{Services.LocationService.TimeOffset}");
            if (ImGui.Button("重新迁移标题画面"))
            {
                Services.MigrationService.MigrateTitleScreenV2Presets();
            }

            ImGui.TextUnformatted($"大厅UI阶段 {Services.LobbyService.LobbyUiStage}");
            ImGui.TextUnformatted($"标题过场已加载 {Services.LobbyService.TitleCutsceneIsLoaded}");
            if (ImGui.Button("重新加载标题画面UI"))
            {
                Services.LobbyService.ReloadTitleScreenUi();
            }

            if (ImGui.Button("重新加载标题画面配色"))
            {
                Services.LobbyService.RecolorTitleScreenUi();
            }

            if (ImGui.Button("重新加载标题画面"))
            {
                Services.LobbyService.ReloadTitleScreen();
            }

            ImGui.TextUnformatted($"可用资料片 {UIState.Instance()->PlayerState.MaxExpansion}");
            if (ImGui.CollapsingHeader("版本"))
            {
                var framework = Framework.Instance();
                ImGui.TextUnformatted(
                    $"Game version: {framework->GameVersionString} {framework->GameVersionString.Length}");
                ImGui.TextUnformatted(
                    $"Heavensward: {framework->ExVersions.GetValue(0)?.VersionString} {framework->ExVersions.GetValue(0)?.VersionString.Length}");
                ImGui.TextUnformatted(
                    $"Stormblood: {framework->ExVersions.GetValue(1)?.VersionString} {framework->ExVersions.GetValue(1)?.VersionString.Length}");
                ImGui.TextUnformatted(
                    $"Shadowbringers: {framework->ExVersions.GetValue(2)?.VersionString} {framework->ExVersions.GetValue(2)?.VersionString.Length}");
                ImGui.TextUnformatted(
                    $"Endwalker: {framework->ExVersions.GetValue(3)?.VersionString} {framework->ExVersions.GetValue(3)?.VersionString.Length}");
                ImGui.TextUnformatted(
                    $"Dawntrail: {framework->ExVersions.GetValue(4)?.VersionString} {framework->ExVersions.GetValue(4)?.VersionString.Length}");
            }

            if (ImGui.Button("房屋测试"))
            {
                Services.LobbyService.HousingTest();
            }

            ImGui.Checkbox("忽略季节性日期检查", ref Services.ConfigurationService.IgnoreSeasonalDateCheck);
            GuiUtils.DrawAnimationControls("Test animations controls", ref animationModel, true);
            if (ImGui.Button("播放动画"))
            {
                Services.LobbyService.Animate();
            }

            ImGui.Text($"角色是否空闲：{Services.LobbyService.CurrentCharacter != null && Services.LobbyService.IsCharacterIdle(Services.LobbyService.CurrentCharacter)}");
        }
    }
}