using System.ComponentModel;

public enum UserRole
{
    [Description("Admin")]
    Admin = 0,
    [Description("User")]
    User = 1,
    [Description("Guest")]
    Guest = 2
}