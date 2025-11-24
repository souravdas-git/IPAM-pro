using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using IPAM.Helper;
using IPAM.Areas.Master.Models;
using System.Configuration;

namespace IPAM.Controllers
{
    public class UserProfileController : Controller
    {
        // GET: UserProfile
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult UserDashboradProfile()
        {
            string Mailide = Convert.ToString(Session["Mailid"]);
            ViewBag.mailid = Mailide;
            return View();
        }
        public ActionResult GetUser()
        {

            RegistrationModel userDetails = new RegistrationModel();
            string useride = Convert.ToString(Session["UserID"]);
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetUserDetails"),
                    new SqlParameter("@userId",useride)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserRegistration", prm, CommandType.StoredProcedure);
                if (dt.Rows.Count>0)
                {
                    userDetails = Utility.ConvertDataTableToClassObject<RegistrationModel>(dt);
                }
            }
            catch(Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
            return Json(userDetails, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateUser()
        {
            string FileName = string.Empty;
            string NewFileName = string.Empty;
            string Extension = string.Empty;
            string FileNameWithPath = string.Empty;

            string Message = string.Empty;
            string FolderPath = Convert.ToString(ConfigurationManager.AppSettings["ProfileImageUpload"]);
            try
            {
                
                string FirstName = Convert.ToString(Request.Form.Get("_Fname"));
                string LastName = Convert.ToString(Request.Form.Get("_Lname"));
                string Address = Convert.ToString(Request.Form.Get("_Address"));
                string ContactNo = Convert.ToString(Request.Form.Get("_MobileNo"));
                string PinCode = Convert.ToString(Request.Form.Get("_zipcode"));
                string AadharNo = Convert.ToString(Request.Form.Get("_Aadhar"));
                string Gender = Convert.ToString(Request.Form.Get("_Gender"));
                string PanNo = Convert.ToString(Request.Form.Get("_PanNo"));
                string Userid = Convert.ToString(Session["UserID"]);

                if (Request.Files.Count > 0)
                {
                    HttpPostedFileBase Files = Request.Files["ImageUpload"];
                    FileName = Files.FileName;

                    NewFileName = Guid.NewGuid().ToString();
                    Extension = FileName.Substring(FileName.LastIndexOf(".") + 1).ToLower();
                    FileNameWithPath = FolderPath + NewFileName + "." + Extension;
                    Files.SaveAs(Server.MapPath(FileNameWithPath));

                }
                else
                {
                    Message = "Not Success";
                    return Json(Message, JsonRequestBehavior.AllowGet);
                }

                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","UpdateUser"),
                    new SqlParameter("@Fname",FirstName),
                    new SqlParameter("@Lname",LastName),
                    new SqlParameter("@add",Address),
                    new SqlParameter("@PhNo",ContactNo),
                    new SqlParameter("@pincode",PinCode),
                    new SqlParameter("@aadhar",AadharNo),
                    new SqlParameter("@gender",Gender),
                    new SqlParameter("@pan",PanNo),
                    new SqlParameter("@Photopath",FileNameWithPath),
                    new SqlParameter("@userId",Userid)

                };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserRegistration", prm, CommandType.StoredProcedure));
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }

        public ActionResult log_out()
        {
            Session.Clear();
            Session.Abandon();
            return Json(new { success = true });

        }

    }
}