namespace StaProject.Models;

public class UsersResponse
{
    public List<User> Users { get; set; } = [];
    public int Total { get; set; }
    public int Skip { get; set; }
    public int Limit { get; set; }
}
