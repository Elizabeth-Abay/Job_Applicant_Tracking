namespace IBT_BE_Proj.Service;

using IBT_BE_Proj.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IBT_BE_Proj.DTO;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;


public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string SigningKey { get; init; } = string.Empty;
    public string Issuer {  get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;

}

public class TokenService: TokenServiceInterface
{
    // user already verified - so we get the userId and role
    // sign access tokens

    private readonly JwtOptions _options;


    // IOptions dictate how the properties gets loaded from the app.settings
    public TokenService(IOptions<JwtOptions> options)
    {
        this._options = options.Value;
        // bc it is wrapped with IOptions
    }

    public string CreateAccessToken(TokenDTO tokenInfo  )
    {
        // tokenInfo - id , role (Applicant , Adminstrative)
        // claim - information about the authenticated user
        // this claim info will be available via HttpContext.User
        // claims are stored in the payload of the jwt token
        // claims - name and value - JwtRegisteredClaimNames.sthg , value
        // registered claims - sub , iss , exp , jti
        // public claims - defined by anyone , private / custom claims - defined by u

        // payload info
        // claims only accepts strings and they are used for identification
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub , tokenInfo.id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti  , Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role , tokenInfo.role.ToString())
        };

        // getting signing key for token
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        // using that as a signing credential
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


        // this is the whole token behavior for all users
        // put expires in here
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);


    }

}