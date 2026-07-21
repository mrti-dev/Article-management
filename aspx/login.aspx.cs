using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTL
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            errUsername.InnerText = "";
            if (!IsPostBack)
            {
                if (Request.Cookies["username"] != null)
                {
                    username.Value = Request.Cookies["username"].Value;
                }
                return;
            }
            else
            {
                string uName = Request.Form["username"];
                string pass = Request.Form["password"];
                string save = Request.Form["checkSaveCockie"];

                if (uName == "admin1" && pass == "123456" && save != "LuuDN")
                {
                    Response.Redirect("QuanLyTaiKhoan.aspx");
                }
                else if (uName == "admin2" && pass == "123456" && save != "LuuDN")
                {
                    Response.Redirect("QuanLyBaiBao.aspx");
                }
                else
                {
                    errUsername.InnerText = "Tài khoản admin không hợp lệ";
                }

                List<user> dsUsers = (List<user>)Application["user"];
                if (dsUsers == null || dsUsers.Count == 0)
                {
                    errUsername.InnerText = "Chưa có tài khoản nào.";
                    return;
                }
                user foundUser = dsUsers.FirstOrDefault(u => u.taikhoan == uName && u.matkhau == pass);

                if (foundUser != null)
                {
                    Session["currentUser"] = foundUser.taikhoan;

                    HttpCookie cookie = new HttpCookie("username");
                    if (save == "LuuDN")
                    {
                        cookie.Value = uName;
                        cookie.Expires = DateTime.Now.AddDays(7);
                    }
                    else
                    {
                        cookie.Expires = DateTime.Now.AddDays(-1); // Xóa cookie
                    }
                    Response.Cookies.Add(cookie);

                    Response.Redirect("home.aspx");
                }
                else
                {
                    errUsername.InnerText = "Tài khoản hoặc mật khẩu không đúng.";
                }
            }
        }
    }
}