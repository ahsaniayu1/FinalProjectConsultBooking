using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFormClient.Models
{
    public class Guest
    {
        public int GuestId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
    }
}