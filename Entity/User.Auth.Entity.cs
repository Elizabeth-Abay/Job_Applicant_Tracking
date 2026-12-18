namespace IBT_BE_Proj.Entity;

using System;

public class UserAuthEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = "example@gmail.com";
    public string PasswordHash { get; set; } = string.Empty;
}