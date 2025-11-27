using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestWPF.API.Models
{
    public partial class User
    {
        public int UserId { get; set; }

        public string Surname { get; set; }

        public string Name { get; set; }

        public string Patronymic { get; set; }

        public string Phone { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public int UserTypeId { get; set; }

    }


    public partial class CreateUser
    {
        public string Surname { get; set; }

        public string Name { get; set; }

        public string Patronymic { get; set; }

        public string Phone { get; set; }

        public string Login { get; set; }

        public string Password { get; set; }

        public int UserTypeId { get; set; }

    }

    public partial class LoginUser
    {
        public string Login { get; set; }

        public string Password { get; set; }
    }

}
