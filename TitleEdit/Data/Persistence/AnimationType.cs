using TitleEdit.Utility;

namespace TitleEdit.Data.Persistence;

public enum AnimationType
{
    [EnumTranslation("Unspecified")]
    Unspecified,
    [EnumTranslation("待机")]
    Idle,
    [EnumTranslation("拔出武器")]
    DrawWeapon,
    [EnumTranslation("情感动作")]
    Emote
}