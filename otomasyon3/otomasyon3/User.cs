using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otomasyon3
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public bool Login(string u, string p)
        {
            return (u == Username && p == Password);
        }
    }
}
