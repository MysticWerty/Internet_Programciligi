using Internet_Programciligi.Models;
using Internet_Programciligi.ViewModels;

namespace Internet_Programciligi.Mapping
{
    public class AppMapper
    {
        public User ToUser(RegisterViewModel model)
        {
            return new User
            {
                FullName = model.FullName,
                UserName = model.Username
            };
        }

        public User ToUser(AdminUserViewModel model)
        {
            return new User
            {
                FullName = model.FullName,
                UserName = model.UserName
            };
        }

        public AdminUserViewModel ToAdminUserViewModel(User user, List<string> roles = null)
        {
            return new AdminUserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName,
                Roles = roles ?? new List<string>()
            };
        }

        public void MapToUser(AdminUserViewModel model, User user)
        {
            user.FullName = model.FullName;
            user.UserName = model.UserName;
        }

        public UserRoleViewModel ToUserRoleViewModel(User user)
        {
            return new UserRoleViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                UserName = user.UserName
            };
        }

        public Homework ToHomework(HomeworkViewModel model, string fileName, string filePath)
        {
            return new Homework
            {
                Title = model.Title,
                Description = model.Description,
                DueDate = model.DueDate,
                ClassroomId = model.ClassroomId,
                StudentId = model.StudentId,
                FileName = fileName,
                FilePath = filePath
            };
        }

        public HomeworkViewModel ToHomeworkViewModel(Homework hw)
        {
            return new HomeworkViewModel
            {
                Title = hw.Title,
                Description = hw.Description,
                DueDate = hw.DueDate,
                ClassroomId = hw.ClassroomId,
                StudentId = hw.StudentId
            };
        }

        public void MapToHomework(HomeworkViewModel model, Homework existing)
        {
            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.DueDate = model.DueDate;
            existing.ClassroomId = model.ClassroomId;
            existing.StudentId = model.StudentId;
        }
    }
}
