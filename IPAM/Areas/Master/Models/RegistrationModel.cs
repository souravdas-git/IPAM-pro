using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IPAM.Areas.Master.Models
{
    public class RegistrationModel
    {
        public string MailId { get; set; }
        public string PasswordHash { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string zipcode { get; set; }
        public string Aadhar { get; set; }
        public string Gender { get; set; }
        public string PanNo { get; set; }
        public string PhotoPath { get; set; }
    }
}