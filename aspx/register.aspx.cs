using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTL.aspx
{
    public partial class register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) return;
            List<user> tk = (List<user>)Application["user"];
            if (tk == null)
            {
                tk = new List<user>();
            }

            string ten = Request.Form.Get("name");
            string matkh = Request.Form.Get("password");
            string taikh = Request.Form.Get("username");
            string sdt = Request.Form.Get("phonenumber");

            string quequan = Request.Form.Get("QueQuan");

            errName.InnerText = "";
            errUsername.InnerText = "";
            errPassword.InnerText = "";
            errPhoneNumber.InnerText = "";

            errQuequan.InnerText = "";

            if (kiemTra(ten, taikh, matkh, sdt, quequan))
            {
                tk.Add(new user
                {
                    ten = ten,
                    taikhoan = taikh,
                    matkhau = matkh,
                    sdt = sdt,
                    quequan = quequan
                });

                Application["user"] = tk;

                Response.Redirect("login.aspx");
            }
            else
            {
                name.Value = ten;
                username.Value = taikh;
                password.Value = matkh;
                phonenumber.Value = sdt;
                QueQuan.Value = quequan;

                return;
            }
        }

        bool kiemTra(string ten, string taikh, string matkh, string sdt, string quequan)
        {
            bool isValid = true;

            if (!Regex.IsMatch(quequan, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                errQuequan.InnerText = "Không chứa số.";
                isValid = false;
            }

            if (!Regex.IsMatch(ten, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                errName.InnerText = "Họ tên không hợp lệ.";
                isValid = false;
            }

            if (taikh.Contains("admin"))
            {
                errUsername.InnerText = "Tài khoảng không được chứa admin.";
                isValid = false;
            }

            if (!Regex.IsMatch(taikh, @"^[a-zA-Z0-9]+$"))
            {
                errUsername.InnerText = "Tên DN không chứa ký tự đặc biệt.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(matkh))
            {
                errPassword.InnerText = "Mật khẩu không được để trống.";
                isValid = false;
            }
            else if (matkh.Contains(" "))
            {
                errPassword.InnerText = "Mật khẩu không được chứa khoảng trắng.";
                isValid = false;
            }

            if (!Regex.IsMatch(sdt, @"^[0-9]+$"))
            {
                errPhoneNumber.InnerText = "SĐT chỉ được chứa số.";
                isValid = false;
            }

            List<user> dsUsers = (List<user>)Application["user"];

            if (dsUsers != null && dsUsers.Any(u => u.taikhoan == taikh))
            {
                errUsername.InnerText = "Tên đăng nhập đã tồn tại.";
                isValid = false;
            }

            if (dsUsers != null && dsUsers.Any(u => u.sdt == sdt))
            {
                errPhoneNumber.InnerText = "Số điện thoại này đã được đăng ký.";
                isValid = false;
            }
            return isValid;
        }
    }
}