namespace IBT_BE_Proj.Utils;

using Microsoft.AspNetCore.Identity;

using IBT_BE_Proj.Entity;


public class HashUtil : HashUtilInterface
{
    private IPasswordHasher<UserAuthEntity> passwordHasher;

    public HashUtil(IPasswordHasher<UserAuthEntity> passwordHasher)
    {
        // using the singelton pattern
        this.passwordHasher = passwordHasher;
    }

    public string hashPassword(string Password) {
        if (Password == null) { throw new Exception("Password to be hashed is null"); }

        return this.passwordHasher.HashPassword(null! ,Password);
    
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = this.passwordHasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);

        return result == PasswordVerificationResult.Success
            || result == PasswordVerificationResult.SuccessRehashNeeded;
    }

}