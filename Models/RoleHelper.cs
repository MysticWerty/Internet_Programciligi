namespace Internet_Programciligi.Models
{
    public static class RoleHelper
    {
        public static string ToTurkish(string role)
        {
            if (role == "Admin")
            {
                return "Yönetici";
            }
            if (role == "Teacher")
            {
                return "Öğretmen";
            }
            if (role == "Student")
            {
                return "Öğrenci";
            }
            return role;
        }
    }
}
