using Articles.Abstractions.Enums;

namespace Articles.Abstractions.Constants;

public static class Role
{
    public const string EOF = nameof(UserRoleType.EOF);
    public const string AUT = nameof(UserRoleType.AUT);
    public const string CORAUT = nameof(UserRoleType.CORAUT);
}