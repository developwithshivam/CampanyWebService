using CompanyMS.Shared.App_CBO;
using CompanyMS.Shared.Common;
using CompanyMS.Shared.DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace CompanyMSServices.Controllers
{
    /// <summary>
    /// Summary description for CmsWebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class CmsWebService : System.Web.Services.WebService
    {
        private string constr;
        public CmsWebService()
        {
            DBconnections dbc = new DBconnections();
            constr = dbc.CMDB;
        }

        [WebMethod]
        public bool SaveorUpdate(MasterCBO masterCBO, List<Employeeinfo> empList)
        {
            bool result = false;
            List<sqlparams> oListSqlParameter = new List<sqlparams>();
            List<string> oListArrSPName = new List<string>();
            int p = 0;
            try
            {
                SqlParameter[] _para =
                {
                    new SqlParameter("@branch_id",masterCBO.branch_id),
                    new SqlParameter("@branch_name",masterCBO.branch_name),
                    new SqlParameter("@branch_department",masterCBO.branch_department),
                    new SqlParameter("@branch_kid",masterCBO.branch_kid),
                    new SqlParameter("@branch_head", masterCBO.branch_head),
                    new SqlParameter("@branchdep_id",masterCBO.branchdep_id),
                    new SqlParameter("@mode",masterCBO.mode)
                };
                oListSqlParameter.Add(new sqlparams(_para));
                oListArrSPName.Add("SP_saveupdatebranch");

                for (p = 0; p < empList.Count; p++)
                {
                    SqlParameter[] _paraemp =
                        {
                        new SqlParameter("@emp_id",empList[p].emp_id),
                        new SqlParameter("@branch_id",empList[p].branch_id),
                        new SqlParameter("@emp_name", empList[p].emp_name),
                        new SqlParameter("@emp_salary", empList[p].emp_salary),
                        new SqlParameter("@emp_emailid", empList[p].emp_emailid),
                        new SqlParameter("@emp_gender", empList[p].emp_gender),
                        new SqlParameter("@emp_branch", empList[p].emp_branch),
                        new SqlParameter("@branch_kid", empList[p].branch_kid),
                        new SqlParameter("@mode", empList[p].mode)

                        };
                    oListSqlParameter.Add(new sqlparams(_paraemp));
                    oListArrSPName.Add("SP_saveupdateemployee");
                }
                result = ModCommon.executesql(oListSqlParameter, oListArrSPName, constr);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                

            }
            return result;
        }
        

        [WebMethod]
        public DataTable Bindbranch()
        {
            DataTable dt = new DataTable("Branches");

            try
            {
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    string str = "select branch_kid,branch_id,branch_name,branch_department,branch_head from Branch_info where isnull(isDeleted,0)=0";
                    using (SqlCommand cmd = new SqlCommand(str, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                        //gvBranch.DataSource = dt;
                        //gvBranch.DataBind();

                    }
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;

            }
            return dt;
        }

        [WebMethod]
        public DataTable BindbranchHis()
        {
            DataTable dt = new DataTable("BranchHis");
            try
            {
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    string str = "select branch_kid,branch_id,branch_name,branch_department,branch_head from Branch_info where isnull(isDeleted,0)=1";
                    using (SqlCommand cmd = new SqlCommand(str, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                    }
                }
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
                string msg = ex.Message;

            }
            return dt;
        }
        [WebMethod]
        public DataTable Loademployeebybranchview(string branch_kid)
        {
            DataTable dt = new DataTable("LoadempBranchView");

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    string str = "select emp_id,emp_name,emp_salary,emp_emailid,emp_gender,emp_branch,branch_id,branch_kid from Employeeinfo where branch_kid = @branch_kid and isnull(isDeleted,0)=1";
                    using (SqlCommand cmd = new SqlCommand(str, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@branch_kid", branch_kid);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }

                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                //Response.Write(ex.Message);
            }

            return dt;

        }
        [WebMethod]
        public DataTable Loadempbybranchadd(string branch_kid)
        {
            DataTable dt = new DataTable("LoadEmpAdd");

            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    string str = "select emp_id,emp_name,emp_salary,emp_emailid,emp_gender,emp_branch,branch_id,branch_kid from Employeeinfo where branch_kid = @branch_kid and isnull(isDeleted,0)=0";
                    using (SqlCommand cmd = new SqlCommand(str, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@branch_kid", branch_kid);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                    }

                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                //Response.Write(ex.Message);
            }
            return dt;
        }
        [WebMethod]
        public DataTable switchtoupdateview(string branch_kid)
        {
            DataTable dt = new DataTable("SwitchUpView");
            using (SqlConnection con = new SqlConnection(constr))
            {
                string str = "select branch_kid,branch_id,branch_name,branch_department,branch_head,branchdep_id from Branch_info where branch_kid = @branch_kid and isnull(isDeleted,0)=1";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@branch_kid", branch_kid);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    //DataTable dt = new DataTable();
                    da.Fill(dt);
                }
            }
            return dt;

        }

        [WebMethod]
        public DataTable Switchtoupdateadd(string branch_kid)
        {
            DataTable dt = new DataTable("SwitchUpAdd");
            using (SqlConnection con = new SqlConnection(constr))
            {
                string str = "select branch_kid,branch_id,branch_name,branch_department,branch_head,branchdep_id from Branch_info where branch_kid = @branch_kid";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@branch_kid", branch_kid);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        [WebMethod]
        public DataTable GetMenuData(int RoleId)
        {
            DataTable dt = new DataTable("getmenudata");
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    string str = "select m.Menuid,m.MenuText,m.NavigationUrl,m.perentid from tbl_Menu m inner join RoleMenu r on m.Menuid = r.Menuid where r.RoleId = @Roleid";
                    using (SqlCommand cmd = new SqlCommand(str, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@RoleId", RoleId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);

                    }

                }
            }
            catch (Exception ex)
            {
               // Response.Write(ex.Message);

            }
            return dt;
        }

        [WebMethod]

        public DataTable ValidateUser(string Username, string Password)
        {
            DataTable dt = new DataTable("validateuser");
            //DataRow dtrow = dt.NewRow();
                 dt = ModCommon.Validteuser(Username, Password, constr);
            return dt;
        }

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello duniya";
        }

    }
}
