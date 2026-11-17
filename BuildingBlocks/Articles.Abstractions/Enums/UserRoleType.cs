using System.ComponentModel;

namespace Articles.Abstractions.Enums;

public enum UserRoleType
{
    // Cross-domain: 1-9
    [Description("Editorial Office")]
    EOF = 1,

    // submission: 11 - 19
    [Description("Author")]
    AUT = 11,

    //المؤلف المسؤول عن المراسلات
    [Description("Corresponding Author")]
    CORAUT
}
