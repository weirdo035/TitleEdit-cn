using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace TitleEdit.Windows.Tabs
{
    internal class AboutTab : AbstractTab
    {
        public override string Title => "关于";

        public override void Draw()
        {
            base.Draw();
            using var textWrapPos = ImRaii.TextWrapPos(ImGui.GetFontSize() * 28);
            ImGui.TextWrapped("欢迎使用 Title Edit V3，这是原插件的完全重制版。");
            ImGui.TextWrapped("如果你遇到已知问题列表中未列出的问题，或掌握有价值的相关信息，可以通过插件安装器中的反馈按钮，或在 #plugin-help-forum 的 Title Edit 帖子中反馈。");

            ImGui.TextWrapped("如需更多预设，请前往 Dalamud 官方 Discord 的 #preset-sharing 频道。");

            if (ImGui.CollapsingHeader($"Tips and tricks##{Title}"))
            {
                WrappedBulletText("按住 Ctrl 点击大多数滑块/拖动输入框可手动输入数值");
                WrappedBulletText("按住 Alt 拖动大多数输入框可缓慢调整数值");
                WrappedBulletText("按住 Shift 拖动大多数输入框可快速调整数值");
                WrappedBulletText("未登录时可按 Ctrl+T 打开此窗口");
            }

            if (ImGui.CollapsingHeader($"Known Issues##{Title}"))
            {
                ImGui.TextWrapped("除非另有说明，以下问题仅影响角色或标题画面");
                WrappedBulletText("在住宅区时，世界和角色加载时间较长");
                WrappedBulletText("部分背景音乐不会循环播放");
                WrappedBulletText("启用实验性场景布局后，每次加载场景时部分特效对象都会播放，常见于副本中");
                WrappedBulletText("实验性布局保存功能整体上不太稳定");
            }

            if (ImGui.CollapsingHeader($"Planned Features##{Title}"))
            {
                ImGui.TextWrapped("以下内容尚未确认或研究，也没有计划日期，只是我个人认为不错的想法");
                WrappedBulletText("角色选择界面随从支持");
                WrappedBulletText("角色选择界面装饰支持");
                WrappedBulletText("布局编辑器，可开关地图的某些部分");
                WrappedBulletText("预设节日选择器");
            }

            if (ImGui.CollapsingHeader($"Credits##{Title}"))
            {
                WrappedBulletText("Speedas - 金曦之遗辉版本初步更新，3.0 插件完全重写");
                WrappedBulletText("attick - Title Edit 1.0 以及 2.0 的许多功能");
                WrappedBulletText("perchbird - 自定义标题画面及配套功能，在金曦之遗辉前维护插件");
                WrappedBulletText("ff-meli - 当前播放 BGM 代码");
                WrappedBulletText("goat - 山羊般的个体");
            }
        }

        private void WrappedBulletText(string text)
        {
            ImGui.Bullet();
            ImGui.TextWrapped(text);
        }
    }
}