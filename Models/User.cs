using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Models
{
   public class User
    {
        public int Id { get; set; }        // User ID
        public string Email { get; set; }   // Email
        public string Password { get; set; } // Password
        public string Role { get; set; }    // Admin/User
    }
}
