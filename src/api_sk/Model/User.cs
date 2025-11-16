namespace api_sk.Model;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public DateTime? CreateDateTime { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedDateTime { get; set; }
    public int? UpdatedBy { get; set; }
}

