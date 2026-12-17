namespace Internet_Programciligi.ViewModels
{
    public class UserRoleViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public List<RoleCheckItem> Roles { get; set; } = new List<RoleCheckItem>();
    }

    public class RoleCheckItem
    {
        public string RoleName { get; set; }
        public bool Selected { get; set; }
    }
}
