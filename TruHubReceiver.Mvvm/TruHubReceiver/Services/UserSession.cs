using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace TruHubReceiver.Services
{
    public class UserSession
    {
        private static UserSession? _instance;
        public static UserSession Instance => _instance ??= new UserSession();


        private UserSession() { }
		public string? Email { get; set; }
		public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public string? UserEmail { get; set; }
        public string? Password { get; set; }
        public string? Token { get; set; }
        public int Id { get; set; }

        public void Reset()
        {
            Email = null;
            UserName = null;
            UserRole = null;
            UserEmail = null;
            Password = null;
            Token = null;
            Id = 0;
        }
    }

}
