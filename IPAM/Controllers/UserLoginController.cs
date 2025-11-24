using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using IPAM.Helper;
namespace IPAM.Controllers
{
    public class UserLoginController : Controller
    {
        // GET: UserLogin
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult CheckUserLogin(string mailid,string psw)
        {
            string Message = string.Empty;
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","UserLogin"),
                    new SqlParameter("@Mail",mailid),
                    new SqlParameter("@PassWord",psw)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserRegistration", prm, CommandType.StoredProcedure);
                if (dt.Rows.Count>0)
                {
                    Message = Convert.ToString(dt.Rows[0]["status"]);
                    Session["Mailid"] = Convert.ToString(dt.Rows[0]["Mailid"]);
                    Session["UserID"] = Convert.ToString(dt.Rows[0]["UserID"]);
                }
                else
                {
                    Message = Convert.ToString(dt.Rows[0]["status"]);
                }
            }
            catch(Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
            return Json(Message, JsonRequestBehavior.AllowGet);
        }
    }
}