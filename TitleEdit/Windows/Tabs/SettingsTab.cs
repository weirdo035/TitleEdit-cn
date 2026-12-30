using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility.Raii;
using TitleEdit.Utility;

namespace TitleEdit.Windows.Tabs
{
    internal class SettingsTab : AbstractTab
    {
        public override string Title => "设置";

        public override void Draw()
        {
            base.Draw();
            if (SettingCheckbox($"追踪玩家位置##{Title}", ref Services.ConfigurationService.TrackPlayerLocation))
            {
                Services.LayoutService.SettingsUpdated();
            }

            ImGuiComponents.HelpMarker("持续追踪玩家位置，以便在你登出的地点显示角色");
            using (ImRaii.Disabled(!Services.ConfigurationService.TrackPlayerLocation))
            {
                SettingCheckbox($"定期保存", ref Services.ConfigurationService.PeriodicSaving);
                using (ImRaii.Enabled()) ImGuiComponents.HelpMarker("Periodically save incase of a crash or process termination");

                ImGui.SetNextItemWidth(6f * ImGui.GetFontSize());
                var savePeriod = Services.ConfigurationService.SavePeriod;
                if (ImGui.InputInt($"保存间隔（秒）", ref savePeriod))
                {
                    Services.ConfigurationService.SavePeriod = Math.Max(1, savePeriod);
                    Services.ConfigurationService.Save();
                }

                using var color = ImRaii.PushColor(ImGuiCol.Text, GuiUtils.WarningColor);
                if (SettingCheckbox($"实验性：保存场景布局", ref Services.ConfigurationService.SaveLayout))
                {
                    Services.LayoutService.SettingsUpdated();
                    Services.LocationService.LayoutSettingsUpdated();
                }

                color.Pop();
                using (ImRaii.Enabled()) ImGuiComponents.HelpMarker("实验性功能：保存世界场景布局（例如推进主线任务时发生的变化）。\n在野外效果尚可，但在副本中经常出现问题。");
                color.Push(ImGuiCol.Text, GuiUtils.WarningColor);
                if (SettingCheckbox($"实验性：在副本内保存场景布局", ref Services.ConfigurationService.SaveLayoutInInstance))
                {
                    Services.LayoutService.SettingsUpdated();
                    Services.LocationService.LayoutSettingsUpdated();
                }

                color.Pop();
                using (ImRaii.Enabled()) ImGuiComponents.HelpMarker("发生变化后重新扫描布局可能会导致低配电脑出现卡顿。\n你可以单独在副本内关闭该功能");
                color.Push(ImGuiCol.Text, GuiUtils.WarningColor);
                if (SettingCheckbox($"实验性：保存房屋布局", ref Services.ConfigurationService.SaveHousing))
                {
                    Services.LayoutService.SettingsUpdated();
                    Services.LocationService.LayoutSettingsUpdated();
                }

                color.Pop();

                SettingCheckbox($"保存表情动作", ref Services.ConfigurationService.SaveAnimation);
                using (ImRaii.Enabled()) ImGuiComponents.HelpMarker("保存你的 /cpose 姿势类型、拔刀状态以及跳舞、坐下等循环动作。");
                using (ImRaii.Disabled(!Services.ConfigurationService.SaveAnimation))
                {
                    SettingCheckbox($"禁用角色物理效果", ref Services.ConfigurationService.SaveAnimationDisablePhysics);
                    using (ImRaii.Enabled()) ImGuiComponents.HelpMarker("某些动作或姿势可能导致过度晃动，如果这让你感到困扰，请勾选此项以禁用物理效果。\n此项仅在使用该特定“上次位置”预设时影响角色选择画面。");
                    SettingCheckbox($"将待机状态保存为未指定", ref Services.ConfigurationService.SaveAnimationIdleAsUnspecified);
                    using (ImRaii.Enabled()) ImGuiComponents.HelpMarker("将基础站立姿势保存为未指定动作，从而允许全局动作设置覆盖它。\n适用于希望插件记住你坐在长椅上，但在只是站立时仍播放其他动作的情况。");
                }

                SettingCheckbox($"保存坐骑", ref Services.ConfigurationService.SaveMount);
                SettingCheckbox($"保存歌曲", ref Services.ConfigurationService.SaveBgm);
                SettingCheckbox($"保存艾欧泽亚时间", ref Services.ConfigurationService.SaveTime);
                ImGuiComponents.HelpMarker("If unchecked in-game time will be used instead of the time you logged off at.");
            }

            ImGui.Separator();
            SettingCheckbox($"在相同背景音乐的场景间切换时不要重新播放 BGM", ref Services.ConfigurationService.DontInterruptMusicOnSceneSwitch);
            SettingCheckbox($"启用季节性彩蛋", ref Services.ConfigurationService.SeasonalEasterEggs);
            ImGui.Separator();
            SettingCheckbox($"在角色选择画面添加一个打开此窗口的按钮", ref Services.ConfigurationService.DrawCharacterSelectButton);
            SettingCheckbox($"加载时显示当前画面名称", ref Services.ConfigurationService.DisplayTitleToast);
            if (SettingCheckbox($"在角色选择画面隐藏角色名", ref Services.ConfigurationService.HideCharacterSelectNames))
            {
                Services.LobbyService.HideCharacterSelectNamesSettingUpdated();
            }

            ImGuiComponents.HelpMarker("在分享角色选择预设时隐藏你的名字");
            ImGui.Separator();
            SettingCheckbox($"使用当前登录角色名作为默认预设作者名", ref Services.ConfigurationService.UseCharacterNameAsAuthor);
            using (ImRaii.Disabled(Services.ConfigurationService.UseCharacterNameAsAuthor))
                if (ImGui.InputText($"默认作者名", ref Services.ConfigurationService.DefaultAuthorName, 256))
                    Services.ConfigurationService.Save();
            SettingCheckbox($"隐藏内置预设", ref Services.ConfigurationService.HideBuiltInPresets);
            ImGuiComponents.HelpMarker("这也会将它们从随机池中移除");
            SettingCheckbox($"隐藏原版预设", ref Services.ConfigurationService.HideVanillaPresets);
            ImGuiComponents.HelpMarker("这也会将它们从随机池中移除");
        }

        private bool SettingCheckbox(string label, ref bool value, bool save = true)
        {
            if (ImGui.Checkbox(label, ref value))
            {
                if (save) Services.ConfigurationService.Save();
                return true;
            }

            return false;
        }
    }
}