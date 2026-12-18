namespace IBT_BE_Proj.Service;

using IBT_BE_Proj.DTO;

public interface TokenServiceInterface
{
    // user already verified - so we get the userId and role
    // sign access tokens
    public string CreateAccessToken(TokenDTO tokenInfo);

}