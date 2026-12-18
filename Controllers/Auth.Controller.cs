namespace IBT_BE_Proj.Controller;

using Microsoft.AspNetCore.Mvc;
using IBT_BE_Proj.DTO;
using IBT_BE_Proj.Service;
using IBT_BE_Proj.Entity;



[Route("/api/v1/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AuthServiceInterface authService;

    public AuthController(AuthServiceInterface authService)
    {
        this.authService = authService;
    }

    [HttpPost("sign-up")]
    public ActionResult<string> Register([FromBody] UserAuthDTO userInfo)
    {
        //UserAuthDTO userInfo = request.Body; this wld be wrong
        // bc the req.Body is a system.IO not a specific object

        Console.Write("Hello");

        string user = this.authService.signUp(userInfo);



        return Ok(user);


    }


    //[HttpPost("log-in")]
    //public ActionResult<UserAuthEntity> LogIn([FromBody] UserAuthDTO userInfo)
    //{
    //    UserAuthEntity loggedInUser;
    //}
}