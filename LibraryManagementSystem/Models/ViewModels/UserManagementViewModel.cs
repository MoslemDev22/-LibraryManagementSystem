
using System.Collections.Generic;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class UserManagementViewModel
    {
        public UserManagementViewModel()
        {
            Users = new List<UserItemViewModel>();
        }

        public List<UserItemViewModel> Users { get; set; }
    }

    public class UserItemViewModel
    {
        public string Id { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public IList<string> Roles { get; set; }
    }
}
