using TitleEdit.Utility;

namespace TitleEdit.Data.Persistence
{

    public enum CameraFollowMode
    {
        [EnumTranslation("Use user setting")]
        Inherit = 0, // Only used in presets
        [EnumTranslation("角色模型位置", tooltip: "骑乘坐骑发生偏移时，镜头仍对准实际角色模型")]
        ModelPosition = 1,
        [EnumTranslation("静态角色对象位置", tooltip: "镜头对准角色游戏内位置，忽略坐骑模型偏移")]
        ObjectPosition = 2
    }
}
