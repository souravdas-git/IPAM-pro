using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace IPAM.Areas.Master.Models
{
    public class UserMstModel
    {

        public string UserId { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public string Username { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string ZipCode { get; set; }
        public string MailID { get; set; }
        public string DOB { get; set; }
        public string PanNO { get; set; }
        public string AadharNo { get; set; }
        public string Gender { get; set; }
        public string Cast { get; set; }
        public string MaterialStatus { get; set; }
    }
    public class CountryModel
    {
        public string Cid { get; set; }
        public string CName { get; set; }
    }
    public class StateModel
    {
        public string Sid { get; set; }
        public string SName { get; set; }
    }
    public class CityModel
    {
        public string CIid { get; set; }
        public string CIName { get; set; }
    }
    public class EmployeeModel
    {
        public string EmployeeName { get; set; }
        public string MailID { get; set; }
        public string MobileNo { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string CName { get; set; }
        public string SName { get; set; }
        public string CIName { get; set; }

    }
    public class AutocompleteModel
    {
        public string UserId { get; set; }
        public string Fname { get; set; }
        public string UserName { get; set; }
    }
}