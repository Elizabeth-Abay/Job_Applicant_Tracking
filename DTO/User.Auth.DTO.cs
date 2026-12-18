namespace IBT_BE_Proj.DTO;

public record UserAuthDTO
{
    // we need to make the property public bc the getter and setter will inherit the prop of the property
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}


public enum Role
{
    Applicant,
    Administrative
}

public record TokenDTO
{
    public Guid id { get; set; }
    public Role role {  get; set; }

    public TokenDTO(Guid id , Role role)
    {
        this.id = id;
        this.role = role;
    }
}


