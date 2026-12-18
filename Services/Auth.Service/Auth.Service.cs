namespace IBT_BE_Proj.Service; 

using IBT_BE_Proj.Entity;

using IBT_BE_Proj.Utils;

using IBT_BE_Proj.DTO;



public class AuthService : AuthServiceInterface
{
    private readonly HashUtilInterface _hashUtil;
    private readonly TokenServiceInterface _tokenService;




    public AuthService(HashUtilInterface hashUtil , TokenServiceInterface tokenService)
    {
        this._hashUtil = hashUtil;
        this._tokenService = tokenService;
    }

    // signUp , logIn , logOut , refresh
    public string signUp(UserAuthDTO signUpInfo)
    {
        string hashedPassword = this._hashUtil.hashPassword(signUpInfo.Password);

        // then checking if this works
        UserAuthEntity user = new UserAuthEntity()
        {
            Name = signUpInfo.Name,
            Email = signUpInfo.Email,
            PasswordHash = hashedPassword
        };

     
        Guid userId = user.Id;

        // Determine role safely (matches exact domain, not substrings like "foo@bank.com.evil.com")
        bool isAdministrative =
            !string.IsNullOrWhiteSpace(user.Email) &&
            user.Email.Trim().EndsWith("@bank.com", StringComparison.OrdinalIgnoreCase);

        Role role = isAdministrative ? Role.Administrative : Role.Applicant;

        TokenDTO tokenInfo = new TokenDTO(userId, role);

        string accessToken = this._tokenService.CreateAccessToken(tokenInfo);



        return accessToken;
    }

    public string logIn(UserAuthDTO logInInfo)
    {
        string hashedPassword = this._hashUtil.hashPassword(logInInfo.Password);

        // but check here if the password matches and send bool

        // then checking if this works
        UserAuthEntity user = new UserAuthEntity()
        {
            Name = logInInfo.Name,
            Email = logInInfo.Email,
            PasswordHash = hashedPassword
        };

        return "user";

    }
}