namespace IBT_BE_Proj.Service;

using IBT_BE_Proj.Entity;

using IBT_BE_Proj.DTO;

public interface AuthServiceInterface
{
    // signUp , logIn , logOut , refresh
    public string signUp(UserAuthDTO signUpInfo);

    public string logIn(UserAuthDTO logInInfo);

    // for log out send the tokens
    //public UserEntity logOut();
}