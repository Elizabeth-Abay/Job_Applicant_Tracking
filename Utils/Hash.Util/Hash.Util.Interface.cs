namespace IBT_BE_Proj.Utils;


public interface HashUtilInterface
{
    public string hashPassword(string Password);

    public bool VerifyPassword(string hashedPassword, string providedPassword);
}