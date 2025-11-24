using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IPAM.Areas.Master.Models
{
    public class StudentModel
    {
        public string Sid { get; set; }
        public string RollNO { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public string PresentAddress { get; set; }
        public string Contact { get; set; }
        public string Zip { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string GuardainName { get; set; }
        public string GuardianMobile { get; set; }
        public string Occupation { get; set; }
        public string GuardainAge { get; set; }
        
    }
    public class StudentSaveModel
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string Mailid { get; set; }
        public string Address { get; set; }
        public string MobileNO { get; set; }
        public string Pincode { get; set; }
        public string RollNo { get; set; }
        public string ClassID { get; set; }
        public string SectionID { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string GuardianFName { get; set; }
        public string GuardianLName { get; set; }
        public string GuardianMobile { get; set; }
        public string Occupation { get; set; }
        public string Age { get; set; }
        public string StudentID { get; set; }
    }
    public class ClassModel
    {
        public string ClassID { get; set; }
        public string ClassName { get; set; }
    }
    public class SectionModel
    {
        public string SectionID { get; set; }
        public string SectionName { get; set; }
    }
}