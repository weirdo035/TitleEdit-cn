if ("设置".Length -ne 2) {
    Write-Host "【错误】脚本编码不对！请用记事本另存为【UTF-8 带 BOM】。" -ForegroundColor Red
    exit 1
}

$ErrorActionPreference = "Stop"
$root = (Get-Location).Path
$csEnc = New-Object System.Text.UTF8Encoding -ArgumentList $true

if (-not (Get-ChildItem $root -Recurse -Filter "TitleEdit.csproj" -ErrorAction SilentlyContinue)) {
    Write-Host "【错误】当前目录下找不到 TitleEdit.csproj，请先 cd 到 TitleEdit 源码根目录。" -ForegroundColor Red
    exit 1
}

Write-Host "开始完整汉化 TitleEdit：$root" -ForegroundColor Cyan

# 先合并相邻的纯字符串拼接 "..." + "..."
$mergeRegex = [regex]'(?<!\$)"((?:[^"\\]|\\.)*)"\s*\+\s*(?<!\$)"((?:[^"\\]|\\.)*)"'
Get-ChildItem $root -Recurse -Filter *.cs | ForEach-Object {
    $t = [IO.File]::ReadAllText($_.FullName, [Text.Encoding]::UTF8)
    $orig = $t
    while ($mergeRegex.IsMatch($t)) {
        $t = $mergeRegex.Replace($t, '"$1$2"')
    }
    if ($t -ne $orig) {
        [IO.File]::WriteAllText($_.FullName, $t, $csEnc)
    }
}

# 规则1：按文件名精确替换（初始提取）
$raw = @'
Plugin.cs|||"Title Edit Menu"|||"Title Edit 菜单"
Plugin.cs|||"Open Title Edit configuration"|||"打开 Title Edit 配置"
Plugin.cs|||$"Migrated {migratedCount} presets"|||$"已迁移 {migratedCount} 个预设"
Plugin.cs|||$"Migrated v2 config"|||$"已迁移 v2 配置"
Plugin.cs|||$"Couldn't find v2 config"|||$"未找到 v2 配置"

CameraFollowMode.cs|||"Character model position", tooltip: "Keeps camera pointed at the actual character model when offset on a mount"|||"角色模型位置", tooltip: "骑乘坐骑发生偏移时，镜头仍对准实际角色模型"
CameraFollowMode.cs|||"Static character object position", tooltip: "Keep camera pointed at the charater game position ignoring the mounted model offset"|||"静态角色对象位置", tooltip: "镜头对准角色游戏内位置，忽略坐骑模型偏移"

LocationType.cs|||"Title screen"|||"标题画面"
LocationType.cs|||"Character select"|||"角色选择画面"

GroupService.cs|||"Contains all of your title screen presets"|||"包含所有标题画面预设"
GroupService.cs|||"Contains all of your character select presets"|||"包含所有角色选择画面预设"

LobbyService.cs|||"Scene loaded"|||"场景已加载"

LobbyService.LiveEdit.cs|||$"Live editing a {preset.LocationModel.LocationType.ToText()} preset"|||$"正在实时编辑 {preset.LocationModel.LocationType.ToText()} 预设"

LobbyService.Location.cs|||$"Now displaying last recorded location"|||$"正在显示上次记录的位置"
LobbyService.Location.cs|||$" for {characterName}"|||$"（角色：{characterName}）"
LobbyService.Location.cs|||$"Now displaying: {preset.Name}"|||$"正在显示：{preset.Name}"
LobbyService.Location.cs|||$"\nBy {preset.Author}"|||$"\n作者：{preset.Author}"

LobbyService.Title.cs|||$"Tried to load missing {LobbyInfo->CurrentTitleScreenMovieType.ToText()} movie, adjust your settings or get the full game"|||$"尝试加载缺失的 {LobbyInfo->CurrentTitleScreenMovieType.ToText()} 影片，请调整设置或获取完整版游戏"
LobbyService.Title.cs|||"Missing files"|||"文件缺失"

LobbyService.UI.cs|||$"Tried to load missing {LobbyInfo->CurrentTitleScreenType.ToText()} logo, adjust your settings or get the full game"|||$"尝试加载缺失的 {LobbyInfo->CurrentTitleScreenType.ToText()} 标志，请调整设置或获取完整版游戏"
LobbyService.UI.cs|||"Missing files"|||"文件缺失"

PresetService.BasePresets.cs|||"Vanilla A Realm Reborn title screen"|||"原版 重生之境 标题画面"
PresetService.BasePresets.cs|||"Now displaying: A Realm Reborn"|||"正在显示：重生之境"
PresetService.BasePresets.cs|||"Vanilla Heavensward title screen"|||"原版 苍穹之禁城 标题画面"
PresetService.BasePresets.cs|||"Vanilla Stormblood title screen"|||"原版 红莲之狂潮 标题画面"
PresetService.BasePresets.cs|||"Vanilla Shadowbringers title screen"|||"原版 暗影之逆焰 标题画面"
PresetService.BasePresets.cs|||"Vanilla Endwalker title screen"|||"原版 晓月之终途 标题画面"
PresetService.BasePresets.cs|||"Vanilla Dawntrail title screen"|||"原版 金曦之遗辉 标题画面"
PresetService.BasePresets.cs|||"Vanilla Aetherial Sea character select screen"|||"原版 星海 角色选择画面"
PresetService.BasePresets.cs|||"Now displaying: Aetherial Sea"|||"正在显示：星海"

GuiUtils.cs|||"Search"|||"搜索"
GuiUtils.cs|||"Last recorded character location, if nothing was recorded will default to the Nothing selected option"|||"上次记录的角色位置；若未记录则默认为“未选择”选项"
GuiUtils.cs|||"User global location setting"|||"用户全局位置设置"
GuiUtils.cs|||$"{preset.LocationModel.LocationType.ToText()} preset"|||$"{preset.LocationModel.LocationType.ToText()} 预设"
GuiUtils.cs|||$"Zone: {territory.RowId} - {territory.PlaceNameRegion.Value.Name} > {territory.PlaceName.Value.Name}"|||$"区域：{territory.RowId} - {territory.PlaceNameRegion.Value.Name} > {territory.PlaceName.Value.Name}"
GuiUtils.cs|||$"Zone: Unknown"|||$"区域：未知"
GuiUtils.cs|||$"Author: {preset.Author.Replace("%", "%%")}"|||$"作者：{preset.Author.Replace("%", "%%")}"
GuiUtils.cs|||"Selected preset does not exist or failed to load"|||"所选预设不存在或加载失败"
GuiUtils.cs|||$"{group.LocationType.ToText()} group"|||$"{group.LocationType.ToText()} 分组"
GuiUtils.cs|||$"Contains {group.PresetFileNames.Count} preset{(group.PresetFileNames.Count > 1 ? "s" : "")}"|||$"包含 {group.PresetFileNames.Count} 个预设"
GuiUtils.cs|||"Selected group does not exist or failed to load"|||"所选分组不存在或加载失败"
GuiUtils.cs|||"Text color"|||"文字颜色"
GuiUtils.cs|||"Edge color"|||"边缘颜色"
GuiUtils.cs|||"Button highlight color"|||"按钮高亮颜色"
GuiUtils.cs|||"The button highlight color will not be accurate, because the highlight image itself is blue, I tried to work around that by offsetting the color but it's not perfect"|||"按钮高亮颜色可能不准确，因为高亮图像本身是蓝色的；我尝试通过颜色偏移来补偿，但无法做到完美"
GuiUtils.cs|||$"Apply expansion colors"|||$"应用资料片配色"
GuiUtils.cs|||"Expression override"|||"表情覆盖"
GuiUtils.cs|||"None"|||"无"
GuiUtils.cs|||$"Unknown emote {model.FaceId}"|||$"未知表情 {model.FaceId}"
GuiUtils.cs|||"Face camera mode"|||"面向镜头模式"
GuiUtils.cs|||"Pose"|||"姿势"
GuiUtils.cs|||"Skip animation intro"|||"跳过动作开场"
GuiUtils.cs|||"Disable physics"|||"禁用物理效果"
GuiUtils.cs|||"Base pose"|||"基础姿势"
GuiUtils.cs|||$"Pose {x}"|||$"姿势 {x}"

ConfigButtonOverlay.cs|||Title => "Config button overlay"|||Title => "配置按钮悬浮层"

ConfigWindow.cs|||"Title Edit Configuration"|||"Title Edit 配置"
ConfigWindow.cs|||"Buy my cat a treat on Ko-fi"|||"在 Ko-fi 上请我的猫吃零食"

MainWindow.cs|||$"Current character {Services.PlayerState.ContentId:X16}"|||$"当前角色 {Services.PlayerState.ContentId:X16}"
MainWindow.cs|||$"Current weather {Services.WeatherService.WeatherId}"|||$"当前天气 {Services.WeatherService.WeatherId}"
MainWindow.cs|||$"Current lobbymap {Services.LobbyService.CurrentLobbyMap}"|||$"当前大厅地图 {Services.LobbyService.CurrentLobbyMap}"
MainWindow.cs|||$"Current Song {Services.BgmService.CurrentSongId}"|||$"当前歌曲 {Services.BgmService.CurrentSongId}"
MainWindow.cs|||$"Current LobbyMusicIndex {Services.LobbyService.LobbyInfo->CurrentLobbyMusicIndex}"|||$"当前大厅音乐索引 {Services.LobbyService.LobbyInfo->CurrentLobbyMusicIndex}"
MainWindow.cs|||$"Current MountId {location.Mount.MountId}"|||$"当前坐骑ID {location.Mount.MountId}"
MainWindow.cs|||$"Update time {Services.LayoutService.UpdateTime}"|||$"更新时间 {Services.LayoutService.UpdateTime}"
MainWindow.cs|||$"Normalized {Utils.NormalizeAngle(test1) * Utils.RadToDegreeRatio}"|||$"归一化 {Utils.NormalizeAngle(test1) * Utils.RadToDegreeRatio}"
MainWindow.cs|||$"Testing normalizer"|||$"测试归一化"
MainWindow.cs|||$"Time: {Services.LocationService.TimeOffset}"|||$"时间：{Services.LocationService.TimeOffset}"
MainWindow.cs|||"Remigrate title screens"|||"重新迁移标题画面"
MainWindow.cs|||$"LobbyUiStage {Services.LobbyService.LobbyUiStage}"|||$"大厅UI阶段 {Services.LobbyService.LobbyUiStage}"
MainWindow.cs|||$"TitleCutsceneIsLoaded {Services.LobbyService.TitleCutsceneIsLoaded}"|||$"标题过场已加载 {Services.LobbyService.TitleCutsceneIsLoaded}"
MainWindow.cs|||"Reload title screen UI"|||"重新加载标题画面UI"
MainWindow.cs|||"Reload title screen colors"|||"重新加载标题画面配色"
MainWindow.cs|||"Reload title screen"|||"重新加载标题画面"
MainWindow.cs|||$"Available expansion {UIState.Instance()->PlayerState.MaxExpansion}"|||$"可用资料片 {UIState.Instance()->PlayerState.MaxExpansion}"
MainWindow.cs|||"Versions"|||"版本"
MainWindow.cs|||"Housing test"|||"房屋测试"
MainWindow.cs|||"Ignore seasonal date checks"|||"忽略季节性日期检查"
MainWindow.cs|||"Animate"|||"播放动画"
MainWindow.cs|||$"IsCharacterIdle: {Services.LobbyService.CurrentCharacter != null && Services.LobbyService.IsCharacterIdle(Services.LobbyService.CurrentCharacter)}"|||$"角色是否空闲：{Services.LobbyService.CurrentCharacter != null && Services.LobbyService.IsCharacterIdle(Services.LobbyService.CurrentCharacter)}"

AboutTab.cs|||Title => "About"|||Title => "关于"
AboutTab.cs|||"Welcome to Title Edit V3, a full remake of the original plugin."|||"欢迎使用 Title Edit V3，这是原插件的完全重制版。"
AboutTab.cs|||"If you encounter any issues that are not listed in the Known Issues or have information about them that you feel "|||"如果你遇到已知问题列表中未列出的问题，或掌握有价值的相关信息，"
AboutTab.cs|||"would be valuable you can report it via the feedback button in the Plugin Installer or the Title Edit post in #plugin-help-forum."|||"可以通过插件安装器中的反馈按钮，或在 #plugin-help-forum 的 Title Edit 帖子中反馈。"
AboutTab.cs|||"If you're looking for more presets head over to Dalamud's official discord and check out the #preset-sharing channel."|||"如需更多预设，请前往 Dalamud 官方 Discord 的 #preset-sharing 频道。"
AboutTab.cs|||"You can ctrl+click most sliders/drag inputs to enter values manually"|||"按住 Ctrl 点击大多数滑块/拖动输入框可手动输入数值"
AboutTab.cs|||"You can alt+drag most drag inputs to change values slowly"|||"按住 Alt 拖动大多数输入框可缓慢调整数值"
AboutTab.cs|||"You can shift+drag most drag inputs to change values rapidly"|||"按住 Shift 拖动大多数输入框可快速调整数值"
AboutTab.cs|||"You can press ctrl+T to open this window while not logged in"|||"未登录时可按 Ctrl+T 打开此窗口"
AboutTab.cs|||"Unless specifically otherwise said, these issues only affect the character or title screen"|||"除非另有说明，以下问题仅影响角色或标题画面"
AboutTab.cs|||"World and character takes longer to load in when in housing zones"|||"在住宅区时，世界和角色加载时间较长"
AboutTab.cs|||"Certain BGM tracks will not loop"|||"部分背景音乐不会循环播放"
AboutTab.cs|||"With experimental layout enabled some VFX objects will play every time you load the scene often happening in instances"|||"启用实验性场景布局后，每次加载场景时部分特效对象都会播放，常见于副本中"
AboutTab.cs|||"Experimental layout saving being janky in general"|||"实验性布局保存功能整体上不太稳定"
AboutTab.cs|||"These are not confirmed or researched, or have any date planned. They're something I personally think would be nice to have"|||"以下内容尚未确认或研究，也没有计划日期，只是我个人认为不错的想法"
AboutTab.cs|||"Character select companion support"|||"角色选择界面随从支持"
AboutTab.cs|||"Character select ornament support"|||"角色选择界面装饰支持"
AboutTab.cs|||"Layout editor allowing you to turn off/on certain parts of the map"|||"布局编辑器，可开关地图的某些部分"
AboutTab.cs|||"Festival selector for presets"|||"预设节日选择器"
AboutTab.cs|||"Speedas - initial Dawntrail update, full plugin rewrite to 3.0"|||"Speedas - 金曦之遗辉版本初步更新，3.0 插件完全重写"
AboutTab.cs|||"attick - Title Edit 1.0 and many functions of 2.0"|||"attick - Title Edit 1.0 以及 2.0 的许多功能"
AboutTab.cs|||"perchbird - Custom title screens and supporting features, maintaining the plugin before Dawntrail"|||"perchbird - 自定义标题画面及配套功能，在金曦之遗辉前维护插件"
AboutTab.cs|||"ff-meli - BGM now playing code"|||"ff-meli - 当前播放 BGM 代码"
AboutTab.cs|||"goat - being a caprine individual"|||"goat - 山羊般的个体"

AbstractTab.cs|||"Error encountered: "|||"遇到错误："
AbstractTab.cs|||"Ok"|||"确定"

DisplayTypeTab.cs|||Title => "Display"|||Title => "显示"
DisplayTypeTab.cs|||"Title screen"|||"标题画面"
DisplayTypeTab.cs|||"Title screen setting"|||"标题画面设置"
DisplayTypeTab.cs|||"Default title screen logo"|||"默认标题画面标志"
DisplayTypeTab.cs|||"Override preset title screen logo setting"|||"覆盖预设标题画面标志设置"
DisplayTypeTab.cs|||"Default title screen colors"|||"默认标题画面配色"
DisplayTypeTab.cs|||"Override preset title screen colors"|||"覆盖预设标题画面配色"
DisplayTypeTab.cs|||"Default title screen movie"|||"默认标题画面影片"
DisplayTypeTab.cs|||"Defines the cinematic that plays when idling in title screen for 60 seconds"|||"定义在标题画面闲置 60 秒时播放的过场动画"
DisplayTypeTab.cs|||"Override preset title screen movie setting"|||"覆盖预设标题画面影片设置"
DisplayTypeTab.cs|||"Character select screen"|||"角色选择画面"
DisplayTypeTab.cs|||"Nothing selected setting"|||"未选择时的设置"
DisplayTypeTab.cs|||"Global character setting"|||"全局角色设置"
DisplayTypeTab.cs|||"Override preset emote setting"|||"覆盖预设动作表情设置"
DisplayTypeTab.cs|||"Camera follow mode"|||"镜头跟随模式"
DisplayTypeTab.cs|||"Character overrides"|||"角色覆盖设置"
DisplayTypeTab.cs|||"Location"|||"位置"
DisplayTypeTab.cs|||"All characters configured"|||"所有角色均已配置"
DisplayTypeTab.cs|||$"[G] {entry.Value.Name}"|||$"[全局] {entry.Value.Name}"

GroupTab.cs|||Title => "Groups"|||Title => "分组"
GroupTab.cs|||"Unsaved Title Screen group"|||"未保存的标题画面分组"
GroupTab.cs|||"Duplicate group"|||"复制分组"
GroupTab.cs|||"New Title Screen group"|||"新建标题画面分组"
GroupTab.cs|||"New Character Select group"|||"新建角色选择分组"
GroupTab.cs|||"Name"|||"名称"
GroupTab.cs|||"Add preset"|||"添加预设"
GroupTab.cs|||"Save"|||"保存"
GroupTab.cs|||"Cancel"|||"取消"
GroupTab.cs|||"Delete"|||"删除"
GroupTab.cs|||"Are you sure you want to delete the preset, this is unrecoverable."|||"确定要删除该预设吗？此操作无法恢复。"
GroupTab.cs|||"Yes"|||"是"
GroupTab.cs|||"No"|||"否"

PresetTab.cs|||Title => "Presets"|||Title => "预设"
PresetTab.cs|||"Create new preset"|||"新建预设"
PresetTab.cs|||"Duplicate preset"|||"复制预设"
PresetTab.cs|||"Export to clipboard"|||"导出到剪贴板"
PresetTab.cs|||"Export to file"|||"导出到文件"
PresetTab.cs|||"Import from clipboard"|||"从剪贴板导入"
PresetTab.cs|||"Import from file"|||"从文件导入"
PresetTab.cs|||"Character state"|||"角色状态"
PresetTab.cs|||"Name"|||"名称"
PresetTab.cs|||"Author"|||"作者"
PresetTab.cs|||"Preset Type"|||"预设类型"
PresetTab.cs|||$"Zone: {territory.RowId} - {territory.PlaceNameRegion.Value.Name} > {territory.PlaceName.Value.Name}"|||$"区域：{territory.RowId} - {territory.PlaceNameRegion.Value.Name} > {territory.PlaceName.Value.Name}"
PresetTab.cs|||$"Zone: Unknown"|||$"区域：未知"
PresetTab.cs|||$"Current zone: {currentTerritory.RowId} - {currentTerritory.PlaceNameRegion.Value.Name} > {currentTerritory.PlaceName.Value.Name}"|||$"当前区域：{currentTerritory.RowId} - {currentTerritory.PlaceNameRegion.Value.Name} > {currentTerritory.PlaceName.Value.Name}"
PresetTab.cs|||"Weather"|||"天气"
PresetTab.cs|||$"Current weather: {weathers[Services.WeatherService.WeatherId].Item1}"|||$"当前天气：{weathers[Services.WeatherService.WeatherId].Item1}"
PresetTab.cs|||"Use Eorzea time"|||"使用艾欧泽亚时间"
PresetTab.cs|||"Time"|||"时间"
PresetTab.cs|||$"Current time: {currentTime / 100:00}:{(currentTime % 100):00}"|||$"当前时间：{currentTime / 100:00}:{(currentTime % 100):00}"
PresetTab.cs|||"Song"|||"歌曲"
PresetTab.cs|||$"Current song: {bgm.DisplayName}"|||$"当前歌曲：{bgm.DisplayName}"
PresetTab.cs|||$"Current song: unknown"|||$"当前歌曲：未知"
PresetTab.cs|||"Position"|||"位置"
PresetTab.cs|||$"Current Position: ({pos.X:F2}; {pos.Y:F2}; {pos.Z:F2})"|||$"当前位置：({pos.X:F2}; {pos.Y:F2}; {pos.Z:F2})"
PresetTab.cs|||$"Current rotation: {Services.ObjectTable.LocalPlayer!.Rotation * Utils.RadToDegreeRatio:F2}"|||$"当前朝向：{Services.ObjectTable.LocalPlayer!.Rotation * Utils.RadToDegreeRatio:F2}"
PresetTab.cs|||$"Character state"|||$"角色状态"
PresetTab.cs|||$"Current mode: {character->MovementMode}"|||$"当前模式：{character->MovementMode}"
PresetTab.cs|||"Last used mount"|||"上次使用的坐骑"
PresetTab.cs|||"Mount"|||"坐骑"
PresetTab.cs|||"The mount that was summoned when the character logged off, can be unmounted"|||"角色登出时召唤的坐骑，可以处于未骑乘状态"
PresetTab.cs|||$"Current mount: {mounts[character->Character.Mount.MountId].Item1}"|||$"当前坐骑：{mounts[character->Character.Mount.MountId].Item1}"
PresetTab.cs|||"\nThis will also save your chocobo's gear and color"|||"\n这也会保存你的陆行鸟装备和颜色"
PresetTab.cs|||$"Current emote state: {animation.AnimationType.ToText()}"|||$"当前表情状态：{animation.AnimationType.ToText()}"
PresetTab.cs|||$"\nPose: {GuiUtils.PoseLabel(animation.CPose)}"|||$"\n姿势：{GuiUtils.PoseLabel(animation.CPose)}"
PresetTab.cs|||"Camera follow mode override"|||"镜头跟随模式覆盖"
PresetTab.cs|||"Camera Position"|||"镜头位置"
PresetTab.cs|||$"Current camera Position: ({pos.X:F2}; {pos.Y:F2}; {pos.Z:F2}) "|||$"当前镜头位置：({pos.X:F2}; {pos.Y:F2}; {pos.Z:F2}) "
PresetTab.cs|||$"Current camera Orientation: ({yaw * Utils.RadToDegreeRatio:F2}; {pitch * Utils.RadToDegreeRatio:F2}; {Services.CameraService.CurrentCamera->Roll * Utils.RadToDegreeRatio:F2}"|||$"当前镜头朝向：({yaw * Utils.RadToDegreeRatio:F2}; {pitch * Utils.RadToDegreeRatio:F2}; {Services.CameraService.CurrentCamera->Roll * Utils.RadToDegreeRatio:F2}"
PresetTab.cs|||"FOV"|||"视野（FOV）"
PresetTab.cs|||$"Current camera FOV: {Services.CameraService.CurrentCamera->Camera.SceneCamera.RenderCamera->FoV:F2}"|||$"当前镜头视野：{Services.CameraService.CurrentCamera->Camera.SceneCamera.RenderCamera->FoV:F2}"
PresetTab.cs|||"Logo"|||"标志"
PresetTab.cs|||"Title screen movie"|||"标题画面影片"
PresetTab.cs|||"Experimental: Save world layout"|||"实验性：保存世界场景布局"
PresetTab.cs|||"Experimental: Save world layout vfx objects"|||"实验性：保存世界场景布局特效对象"
PresetTab.cs|||"Experimental: Save housing layout"|||"实验性：保存房屋布局"
PresetTab.cs|||"There is no layout data collected for this preset, you need to go to the zone of this preset and click Apply Current next to the zone name"|||"此预设尚未收集场景布局数据，你需要前往该预设对应区域，并点击区域名称旁的“应用当前”"
PresetTab.cs|||"Save festivals"|||"保存节日装饰"
PresetTab.cs|||$"Preset file: {preset.FileName}"|||$"预设文件：{preset.FileName}"
PresetTab.cs|||$"Live editing mode enabled!"|||$"已启用实时编辑模式！"
PresetTab.cs|||$"Save"|||$"保存"
PresetTab.cs|||$"Live edit"|||$"实时编辑"
PresetTab.cs|||$"Only works in title or character select screen depending on the selected preset"|||$"仅在标题画面或角色选择画面生效，具体取决于所选预设"
PresetTab.cs|||$"Stop live edit"|||$"停止实时编辑"
PresetTab.cs|||$"Cancel"|||$"取消"
PresetTab.cs|||$"Delete"|||$"删除"
PresetTab.cs|||"Song Info"|||"歌曲信息"
PresetTab.cs|||$"Title: {bgm.Title}"|||$"标题：{bgm.Title}"
PresetTab.cs|||"Location: Unknown"|||"位置：未知"
PresetTab.cs|||$"Location: {bgm.Location}"|||$"位置：{bgm.Location}"
PresetTab.cs|||$"Info: {bgm.AdditionalInfo}"|||$"信息：{bgm.AdditionalInfo}"
PresetTab.cs|||$"File path: {bgm.FilePath}"|||$"文件路径：{bgm.FilePath}"
PresetTab.cs|||"Are you sure you want to delete the preset, this is unrecoverable."|||"确定要删除该预设吗？此操作无法恢复。"
PresetTab.cs|||"Yes"|||"是"
PresetTab.cs|||"No"|||"否"
PresetTab.cs|||"Ok"|||"确定"
PresetTab.cs|||$"Imported \"{preset.Name}\" successfully"|||$"成功导入 \"{preset.Name}\""

SettingsTab.cs|||Title => "Settings"|||Title => "设置"
SettingsTab.cs|||"Save periodically"|||"定期保存"
SettingsTab.cs|||"Save period in seconds"|||"保存间隔（秒）"
SettingsTab.cs|||"Experimental: Save layout"|||"实验性：保存场景布局"
SettingsTab.cs|||"Experimental: Save layout in instance"|||"实验性：在副本内保存场景布局"
SettingsTab.cs|||"Experimental: Save housing layout"|||"实验性：保存房屋布局"
SettingsTab.cs|||"Save emote"|||"保存表情动作"
SettingsTab.cs|||"Disable character physics"|||"禁用角色物理效果"
SettingsTab.cs|||"Save idle state as unspecified"|||"将待机状态保存为未指定"
SettingsTab.cs|||"Save mount"|||"保存坐骑"
SettingsTab.cs|||"Save song"|||"保存歌曲"
SettingsTab.cs|||"Save Eorzea time"|||"保存艾欧泽亚时间"
SettingsTab.cs|||"Don't restart the BGM when switching between scenes where the same BGM is used"|||"在相同背景音乐的场景间切换时不要重新播放 BGM"
SettingsTab.cs|||"Enable seasonal easter eggs"|||"启用季节性彩蛋"
SettingsTab.cs|||"Add a button to character select screen that opens this window"|||"在角色选择画面添加一个打开此窗口的按钮"
SettingsTab.cs|||"Display the name of the current screen when loaded"|||"加载时显示当前画面名称"
SettingsTab.cs|||"Hide character names in character select"|||"在角色选择画面隐藏角色名"
SettingsTab.cs|||"Use the logged in character's name as default preset author name"|||"使用当前登录角色名作为默认预设作者名"
SettingsTab.cs|||"Default author name"|||"默认作者名"
SettingsTab.cs|||"Hide built in presets"|||"隐藏内置预设"
SettingsTab.cs|||"Hide vanilla presets"|||"隐藏原版预设"
'@

$total = 0
$miss = 0
$rules = @{}

foreach ($line in ($raw -split "`r?`n")) {
    if ([string]::IsNullOrWhiteSpace($line)) { continue }
    $parts = $line -split '\|\|\|', 3
    if ($parts.Count -lt 3) { continue }
    $file = $parts[0]
    if (-not $rules.ContainsKey($file)) { $rules[$file] = New-Object System.Collections.ArrayList }
    [void]$rules[$file].Add(@($parts[1], $parts[2]))
}

foreach ($f in (Get-ChildItem $root -Recurse -Filter *.cs)) {
    if (-not $rules.ContainsKey($f.Name)) { continue }
    $text = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8)
    $orig = $text

    foreach ($pair in $rules[$f.Name]) {
        $old = [string]$pair[0]
        $new = [string]$pair[1]
        if ($text.Contains($old)) {
            $text = $text.Replace($old, $new)
            $total++
        } elseif (-not $text.Contains($new)) {
            Write-Warning "[未匹配] $($f.Name) : $old"
            $miss++
        }
    }

    if ($text -ne $orig) {
        [IO.File]::WriteAllText($f.FullName, $text, $csEnc)
        Write-Host "[已修改] $($f.Name)" -ForegroundColor Green
    }
}

# 规则2：补充截图里的长句（不带引号全文替换，兼容换行或拼接）
$plainPairs = @(
    @('Continously track player location to show your character at the location you logged off', '持续追踪玩家位置，以便在你登出的地点显示角色'),
    @('Experimental feature to save world layout (e.g. changes that happen when you progress MSQ).', '实验性功能：保存世界场景布局（例如推进主线任务时发生的变化）。'),
    @('Works fairly well out in the world but often has issues in instances.', '在野外效果尚可，但在副本中经常出现问题。'),
    @('Rescanning the layout after something changes may potentially cause stuttering on low-end systems.', '发生变化后重新扫描布局可能会导致低配电脑出现卡顿。'),
    @('You can switch that functionality off while specifically in instance', '你可以单独在副本内关闭该功能'),
    @('Saves your /cpose type, drawn weapon state and looping emotes like dances and sitting.', '保存你的 /cpose 姿势类型、拔刀状态以及跳舞、坐下等循环动作。'),
    @('Some emotes or poses can cause excessive jiggling, check this to disable physics if that bothers you.', '某些动作或姿势可能导致过度晃动，如果这让你感到困扰，请勾选此项以禁用物理效果。'),
    @('This only affects character select screen when this specific Last Location preset is used.', '此项仅在使用该特定“上次位置”预设时影响角色选择画面。'),
    @('Saves the base standing pose as an unspecified emote which allows your global emote setting to override it.', '将基础站立姿势保存为未指定动作，从而允许全局动作设置覆盖它。'),
    @('Useful when you want the plugin to remember that you were sitting on a bench but still play something else when you were just standing.', '适用于希望插件记住你坐在长椅上，但在只是站立时仍播放其他动作的情况。'),
    @('To hide your name when sharing character select presets', '在分享角色选择预设时隐藏你的名字'),
    @('This will also remove them from the random pool', '这也会将它们从随机池中移除'),
    @('Preset that is used when no character is selected', '未选择任何角色时使用的预设'),
    @('You can only select emotes you have unlocked on any of your characters', '你只能选择任意角色已解锁的动作'),
    @('Try logging into each character if you think any are missing', '如果觉得有遗漏，请尝试登录每个角色')
)

foreach ($f in (Get-ChildItem $root -Recurse -Filter *.cs)) {
    $text = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8)
    $orig = $text
    foreach ($p in $plainPairs) {
        $old = $p[0]; $new = $p[1]
        if ($text.Contains($old)) {
            $text = $text.Replace($old, $new)
            $total++
        }
    }
    if ($text -ne $orig) {
        [IO.File]::WriteAllText($f.FullName, $text, $csEnc)
        Write-Host "[长句已修改] $($f.Name)" -ForegroundColor Green
    }
}

# 规则3：短词/选项（带引号精确替换，避免误伤标识符）
$shortPairs = @(
    @('"Track player location"', '"追踪玩家位置"'),
    @('"Unsheathe weapon"', '"拔出武器"'),
    @('"Apply current"', '"应用当前"'),
    @('"Apply Current"', '"应用当前"'),
    @('"Menu color"', '"菜单颜色"'),
    @('"Idle"', '"待机"'),
    @('"Yaw"', '"偏航"'),
    @('"Pitch"', '"俯仰"'),
    @('"Roll"', '"翻滚"'),
    @('"Head"', '"头部"'),
    @('"Eyes"', '"眼部"')
)

foreach ($f in (Get-ChildItem $root -Recurse -Filter *.cs)) {
    $text = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8)
    $orig = $text
    foreach ($p in $shortPairs) {
        $old = $p[0]; $new = $p[1]
        if ($text.Contains($old)) {
            $text = $text.Replace($old, $new)
            $total++
        }
    }
    if ($text -ne $orig) {
        [IO.File]::WriteAllText($f.FullName, $text, $csEnc)
        Write-Host "[短词已修改] $($f.Name)" -ForegroundColor Green
    }
}

# 兜底：全局把剩余的 "None" 改成 "无"
foreach ($f in (Get-ChildItem $root -Recurse -Filter *.cs)) {
    $text = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8)
    if ($text.Contains('"None"')) {
        $text = $text.Replace('"None"', '"无"')
        [IO.File]::WriteAllText($f.FullName, $text, $csEnc)
        Write-Host "[None 已修改] $($f.Name)" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "TitleEdit 完整汉化完成：成功匹配 $total 条，未匹配 $miss 条。" -ForegroundColor Cyan