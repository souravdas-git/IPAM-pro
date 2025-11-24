using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IPAM.Areas.Master.Models;
using System.Data;
using System.Data.SqlClient;
using IPAM.Helper;
using System.Configuration;


namespace IPAM.Areas.Master.Controllers
{
    public class MasterController : Controller
    {
        // GET: Master/Master
        public ActionResult Index()
        {
            return View();
        }
        #region  student
        public ActionResult Student()
        {
            return View();
        }
        public ActionResult AddUser(UserMstModel UserMstobj)
        {

            string Message = string.Empty;


            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","SaveUser"),
                    new SqlParameter("@Fname",UserMstobj.Fname),
                    new SqlParameter("@Lname",UserMstobj.Lname),
                    new SqlParameter("@Address",UserMstobj.Address),
                    new SqlParameter("@MobileNo",UserMstobj.MobileNo),
                    new SqlParameter("@ZipCode",UserMstobj.ZipCode),
                    new SqlParameter("@MailID",UserMstobj.MailID),
                    new SqlParameter("@DOB",UserMstobj.DOB),
                    new SqlParameter("@PanNO",UserMstobj.PanNO),
                    new SqlParameter("@AadharNo",UserMstobj.AadharNo),
                    new SqlParameter("@Gender",UserMstobj.Gender),
                    new SqlParameter("@Cast",UserMstobj.Cast),
                    new SqlParameter("@MaterialStatus",UserMstobj.MaterialStatus)
                };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserMaster", prm, CommandType.StoredProcedure));
            }
            catch (Exception ex)
            {
                Message = Convert.ToString(ex.Message);
            }
            return Json(Message, JsonRequestBehavior.AllowGet);

        }
        #endregion
        #region Modify_user
        public ActionResult ViewUser()
        {
            return View();
        }
        public ActionResult GetUserList()
        {
            List<UserMstModel> UserList = new List<UserMstModel>();
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","ShowUser")
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserMaster", prm, CommandType.StoredProcedure);
                UserList = Utility.ConvertDataTableToClassObjectList<UserMstModel>(dt);
                return Json(UserList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message), JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetUserById(string UserIde)
        {
            UserMstModel userobj = new UserMstModel();
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetUserById"),
                    new SqlParameter("@UserID",UserIde)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserMaster", prm, CommandType.StoredProcedure);
                userobj = Utility.ConvertDataTableToClassObject<UserMstModel>(dt);
                return Json(userobj, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message), JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ModifyUser()
        {
            return View();
        }
        public ActionResult UpdateUser(UserMstModel userobj)
        {
            string Message = string.Empty;
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","UpdateUser"),
                    new SqlParameter("@UserID",userobj.UserId),
                    new SqlParameter("@Fname",userobj.Fname),
                    new SqlParameter("@Lname",userobj.Lname),
                    new SqlParameter("@Address",userobj.Address),
                    new SqlParameter("@MobileNo",userobj.MobileNo),
                    new SqlParameter("@ZipCode",userobj.ZipCode),
                    new SqlParameter("@MailID",userobj.MailID),
                    new SqlParameter("@DOB",userobj.DOB),
                    new SqlParameter("@PanNO",userobj.PanNO),
                    new SqlParameter("@AadharNo",userobj.AadharNo),
                    new SqlParameter("@Gender",userobj.Gender),
                    new SqlParameter("@Cast",userobj.Cast),
                    new SqlParameter("@MaterialStatus",userobj.MaterialStatus),
                };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserMaster", prm, CommandType.StoredProcedure));
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult UserDelete(UserMstModel userobj)
        {
            string Message = string.Empty;
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","DeleteUser"),
                    new SqlParameter("@UserID",userobj.UserId)

                };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserMaster", prm, CommandType.StoredProcedure));
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion

        #region Dependable_Dropdown
        public ActionResult SearchableCountryState()
        {
            return View();
        }
        public ActionResult GetCountryList()
        {
            List<CountryModel> CountryList = new List<CountryModel>();
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type","GetCountry")
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                //list<countrymodel> countrylist = utility.convertdatatabletoclassobjectlist<countrymodel>(dt);
                CountryList = Utility.ConvertDataTableToClassObjectList<CountryModel>(dt);
                return Json(CountryList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetStateListByCountry(string CountryId)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type","GetState"),
                    new SqlParameter("@CountryID",CountryId)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                List<StateModel> SateList = Utility.ConvertDataTableToClassObjectList<StateModel>(dt);
                return Json(SateList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetCityListByState(string StateId)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type","GetCity"),
                    new SqlParameter("@StateID",StateId)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                List<CityModel> CityList = Utility.ConvertDataTableToClassObjectList<CityModel>(dt);
                return Json(CityList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion

        #region Add and view
        public ActionResult AddView()
        {
            return View();
        }
        public ActionResult AddEdit(UserMstModel UserMstobj)
        {
            string Message = string.Empty;
            string Type = string.Empty;
            if (string.IsNullOrEmpty(UserMstobj.UserId) || UserMstobj.UserId == "0")
            {
                Type = "SaveUser";
            }
            else
            {
                Type = "UpdateUser";
            }
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type",Type),
                    new SqlParameter("@Fname",UserMstobj.Fname),
                    new SqlParameter("@Lname",UserMstobj.Lname),
                    new SqlParameter("@Address",UserMstobj.Address),
                    new SqlParameter("@MobileNo",UserMstobj.MobileNo),
                    new SqlParameter("@ZipCode",UserMstobj.ZipCode),
                    new SqlParameter("@MailID",UserMstobj.MailID),
                    new SqlParameter("@DOB",UserMstobj.DOB),
                    new SqlParameter("@PanNO",UserMstobj.PanNO),
                    new SqlParameter("@AadharNo",UserMstobj.AadharNo),
                    new SqlParameter("@Gender",UserMstobj.Gender),
                    new SqlParameter("@Cast",UserMstobj.Cast),
                    new SqlParameter("@MaterialStatus",UserMstobj.MaterialStatus),
                    new SqlParameter("@UserID",UserMstobj.UserId)
                };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserMaster", prm, CommandType.StoredProcedure));
            }
            catch (Exception ex)
            {
                Message = Convert.ToString(ex.Message);
            }
            return Json(Message, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Filter_Student
        public ActionResult FilterStudent()
        {
            return View();
        }
        public ActionResult GetStudentRollNo()
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetRollNo")
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<StudentModel> RollNolst = Utility.ConvertDataTableToClassObjectList<StudentModel>(dt);
                return Json(RollNolst, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetStudentDetailsByRollNo(string RollNo)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetMultiStudentDetailsByRollNo"),
                    new SqlParameter("@RollNO",RollNo)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<StudentModel> RollNolst = Utility.ConvertDataTableToClassObjectList<StudentModel>(dt);
                return Json(RollNolst, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }

        public ActionResult AddStudent(StudentSaveModel studentSave)
        {
            string Message = string.Empty;
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","SaveStudentInfo"),
                    new SqlParameter("@RollNO",studentSave.RollNo),
                    new SqlParameter("@StuFName",studentSave.FName),
                    new SqlParameter("@StuLName",studentSave.LName),
                    new SqlParameter("@MailID",studentSave.Mailid),
                    new SqlParameter("@Addr",studentSave.Address),
                    new SqlParameter("@StuMbileNO",studentSave.MobileNO),
                    new SqlParameter("@Pincode",studentSave.Pincode),
                    new SqlParameter("@classID",studentSave.ClassID),
                    new SqlParameter("@SectionID",studentSave.SectionID),
                    new SqlParameter("@Gender",studentSave.Gender),
                    new SqlParameter("@DOB",studentSave.DOB),
                    new SqlParameter("@GuardainFName",studentSave.GuardianFName),
                    new SqlParameter("@GuardainLName",studentSave.GuardianLName),
                    new SqlParameter("@GuardainMobileNO",studentSave.GuardianMobile),
                    new SqlParameter("@Occupation",studentSave.Occupation),
                    new SqlParameter("@Age",studentSave.Age)
                };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_StudentInfo", prm, CommandType.StoredProcedure));
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult Pstudent()
        {
            return View();
        }
        public ActionResult GetclassUser()
        {

            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetClass"),
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<ClassModel> classList = Utility.ConvertDataTableToClassObjectList<ClassModel>(dt);
                return Json(classList, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetsectionUser()
        {

            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetSection"),
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<SectionModel> classList = Utility.ConvertDataTableToClassObjectList<SectionModel>(dt);
                return Json(classList, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion

        #region Search Student
        public ActionResult FilterStudentList()
        {
            return View();
        }
        public ActionResult GetStudentDetailsByClassSection(string StudentClass, string StudentSection)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","FilterStudent"),
                    new SqlParameter("@classID",StudentClass==""?null:StudentClass),
                    new SqlParameter("@SectionID",StudentSection==""?null:StudentSection)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<StudentModel> studentModels = Utility.ConvertDataTableToClassObjectList<StudentModel>(dt);
                return Json(studentModels, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion
        #region search Employee
        public ActionResult SearchEmployee()
        {
            return View();
        }
        public ActionResult GetCountry()
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type","GetCountry"),
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                List<CountryModel> countryModels = Utility.ConvertDataTableToClassObjectList<CountryModel>(dt);
                return Json(countryModels, JsonRequestBehavior.AllowGet);
            } catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetStateByCountry(string Countryide)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type","GetState"),
                    new SqlParameter("@CountryID",Countryide)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                List<StateModel> stateList = Utility.ConvertDataTableToClassObjectList<StateModel>(dt);
                return Json(stateList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetCityByState(string stateide)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type","GetCity"),
                    new SqlParameter("@StateID",stateide)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                List<CityModel> cityList = Utility.ConvertDataTableToClassObjectList<CityModel>(dt);
                return Json(cityList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetEmployeeDetailsByCountryStateCity(string CountryIde, string StateIde, string CityIde)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@type", "FilterEmployeeByCountry"),
                    new SqlParameter("@CountryID",CountryIde==""?null:CountryIde),
                    new SqlParameter("@StateID",StateIde==""?null:StateIde),
                    new SqlParameter("@CityID",CityIde==""?null:CityIde)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("USP_GetCountry", prm, CommandType.StoredProcedure);
                List<EmployeeModel> employeesList = Utility.ConvertDataTableToClassObjectList<EmployeeModel>(dt);
                return Json(employeesList, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion

        #region multiSearch Employee
        public ActionResult MultiSearchEmployee()
        {
            return View();
        }

        public ActionResult GetMCountry()
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetMCountry"),
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<CountryModel> countryModels = Utility.ConvertDataTableToClassObjectList<CountryModel>(dt);
                return Json(countryModels, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }

        public ActionResult GetMStateByCountry(string Countryide)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetMState"),
                    new SqlParameter("@CID",Countryide)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<StateModel> stateList = Utility.ConvertDataTableToClassObjectList<StateModel>(dt);
                return Json(stateList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetMCityByState(string stateide)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","GetMCity"),
                    new SqlParameter("@SID",stateide)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<CityModel> cityList = Utility.ConvertDataTableToClassObjectList<CityModel>(dt);
                return Json(cityList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult GetMEmployeeDetailsByCountryStateCity(string CountryIde, string StateIde, string CityIde)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type", "FilterEmployeeByMultiCountry"),
                    new SqlParameter("@CID",CountryIde==""?null:CountryIde),
                    new SqlParameter("@SID",StateIde==""?null:StateIde),
                    new SqlParameter("@CIID",CityIde==""?null:CityIde)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_StudentInfo", prm, CommandType.StoredProcedure);
                List<EmployeeModel> employeesList = Utility.ConvertDataTableToClassObjectList<EmployeeModel>(dt);
                return Json(employeesList, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion
        #region Autocomplete_search
        public ActionResult AutocompleteSearch()
        {
            return View();
        }
        public ActionResult SearchUserAutocomplete(string search)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","AutocompleteTextsearch"),
                    new SqlParameter("@Fname",search)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserMaster", prm, CommandType.StoredProcedure);
                List<AutocompleteModel> Searlist = Utility.ConvertDataTableToClassObjectList<AutocompleteModel>(dt);
                return Json(Searlist, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }

        public ActionResult AutocompleteShowUserList(string _Fname)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","AutocompleteShowUser"),
                    new SqlParameter("@Fname",_Fname)
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserMaster", prm, CommandType.StoredProcedure);
                List<UserMstModel> UserList = Utility.ConvertDataTableToClassObjectList<UserMstModel>(dt);
                return Json(UserList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion
        #region Bluk Delete
        public ActionResult MultiDelete()
        {
            return View();
        }
        public ActionResult Viewemp()
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","ShowEmp")
                };
                DataTable dt = new SQLHelper().ExecuteDataTable("SP_UserMaster", prm, CommandType.StoredProcedure);
                List<UserMstModel> listuser = Utility.ConvertDataTableToClassObjectList<UserMstModel>(dt);
                return Json(listuser, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        public ActionResult DeleteActiveUserRecored(string useride)
        {
            try
            {
                SqlParameter[] prm = new SqlParameter[]
                {
                    new SqlParameter("@Type","DeleteEmp"),
                    new SqlParameter("@UserID",useride)
                };
                string Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserMaster", prm, CommandType.StoredProcedure));
                return Json(Message, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion
        #region single_File-upload
        public ActionResult SingleFileUpload()
        {
            return View();
        }
        public ActionResult SaveDocument()
        {
            string FileName = string.Empty;
            string NewFileName = string.Empty;
            string Extension = string.Empty;
            string FileNameWithPath = string.Empty;
            int FileSize = 0;
            string Message = string.Empty;
            string FolderPath = Convert.ToString(ConfigurationManager.AppSettings["ImageFileUpload"]);
            try
            {
                if (Request.Files.Count > 0)
                {
                    HttpPostedFileBase Files = Request.Files["ImageUploadFile"];
                    FileName = Files.FileName;
                    FileSize = (Files.ContentLength) / 1024;
                    NewFileName = Guid.NewGuid().ToString();
                    Extension = FileName.Substring(FileName.LastIndexOf(".") + 1).ToLower();
                    FileNameWithPath = FolderPath + NewFileName + "." + Extension;
                    Files.SaveAs(Server.MapPath(FileNameWithPath));

                    SqlParameter[] prm = new SqlParameter[]
                    {
                        new SqlParameter("@Type","saveImage"),
                        new SqlParameter("@FileName",FileName),
                        new SqlParameter("@FilePath",FileNameWithPath),
                        new SqlParameter("@FileSize",FileSize)
                    };
                    Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_SaveDocument", prm, CommandType.StoredProcedure));
                    return Json(Message, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Message = "Not Success";
                    return Json(Message, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message), JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region multiple_File-upload
        public ActionResult ImageMultiple()
        {
            return View();
        }
        public ActionResult SaveMultipleDocument()
        {
            string FileName = string.Empty;
            string NewFileName = string.Empty;
            string Extension = string.Empty;
            string FileNameWithPath = string.Empty;
            int FileSize = 0;
            string Message = string.Empty;
            string FolderPath = Convert.ToString(ConfigurationManager.AppSettings["ImageFileUpload"]);
            try
            {
                if (Request.Files.Count > 0)
                {
                    HttpFileCollectionBase Files = Request.Files;
                    for (int i = 0; i < Files.Count; i++)
                    {
                        HttpPostedFileBase file = Files[i];
                        FileName = file.FileName;
                        FileSize = (file.ContentLength) / 1024;
                        NewFileName = Guid.NewGuid().ToString();
                        Extension = FileName.Substring(FileName.LastIndexOf(".") + 1).ToLower();
                        FileNameWithPath = FolderPath + NewFileName + "." + Extension;
                        file.SaveAs(Server.MapPath(FileNameWithPath));

                        SqlParameter[] prm = new SqlParameter[]
                        {
                        new SqlParameter("@Type","saveImage"),
                        new SqlParameter("@FileName",FileName),
                        new SqlParameter("@FilePath",FileNameWithPath),
                        new SqlParameter("@FileSize",FileSize)
                        };
                        Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_SaveDocument", prm, CommandType.StoredProcedure));

                    }
                }
                else
                {
                    Message = "NotSuccess";
                    return Json(Message, JsonRequestBehavior.AllowGet);
                }
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }
        }
        #endregion
        #region Multiselect
        public ActionResult MultiselectBox()
        {
            return View();
        }
        #endregion
        #region Registration
        public ActionResult UserRegistration()
        {
            return View();
        }
        public ActionResult SaveUserRegistration()
        {
            string FileName = string.Empty;
            string NewFileName = string.Empty;
            string Extension = string.Empty;
            string FileNameWithPath = string.Empty;

            string Message = string.Empty;
            string FolderPath = Convert.ToString(ConfigurationManager.AppSettings["ProfileImageUpload"]);
            try
            {
                string Mailid = Convert.ToString(Request.Form.Get("_MailId"));
                string Password = Convert.ToString(Request.Form.Get("_Password"));
                string FirstName = Convert.ToString(Request.Form.Get("_Fname"));
                string LastName = Convert.ToString(Request.Form.Get("_Lname"));
                string Address = Convert.ToString(Request.Form.Get("_Address"));
                string ContactNo = Convert.ToString(Request.Form.Get("_MobileNo"));
                string PinCode = Convert.ToString(Request.Form.Get("_zipcode"));
                string AadharNo = Convert.ToString(Request.Form.Get("_Aadhar"));
                string Gender = Convert.ToString(Request.Form.Get("_Gender"));
                string PanNo = Convert.ToString(Request.Form.Get("_PanNo"));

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
                        new SqlParameter("@Type","Saveuser"),
                        new SqlParameter("@Mail",Mailid),
                        new SqlParameter("@PassWord",Password),
                        new SqlParameter("@Fname",FirstName),
                        new SqlParameter("@Lname",LastName),
                        new SqlParameter("@add",Address),
                        new SqlParameter("@PhNo",ContactNo),
                        new SqlParameter("@pincode",PinCode),
                        new SqlParameter("@aadhar",AadharNo),
                        new SqlParameter("@gender",Gender),
                        new SqlParameter("@pan",PanNo),
                        new SqlParameter("@Photopath",FileNameWithPath)
                    };
                Message = Convert.ToString(new SQLHelper().ExecuteScalar("SP_UserRegistration", prm, CommandType.StoredProcedure));
                return Json(Message, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(Convert.ToString(ex.Message));
            }



        }
        
        #endregion

    }
}