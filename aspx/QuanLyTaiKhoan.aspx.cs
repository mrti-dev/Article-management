using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace BTL.aspx
{
    public partial class QuanLyTaiKhoan : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            List<user> dsUsers = (List<user>)Application["user"];

            if (dsUsers == null)
            {
                dsUsers = new List<user>();
                Application["user"] = dsUsers;
            }

            if (Request.HttpMethod == "POST")
            {
                string editUser = Request.Form["edit"];
                string deleteUser = Request.Form["delete"];
                string action = Request.Form["action"];

                if (action == "search")
                {
                    string ten = Request.Form["name"];
                    string tk = Request.Form["username"];
                    string sdt = Request.Form["phone"];

                    var ketQua = dsUsers.Where(u => (string.IsNullOrEmpty(ten) || (u.ten != null && u.ten.IndexOf(ten, StringComparison.OrdinalIgnoreCase) >= 0))
                    && (string.IsNullOrEmpty(tk) || (u.taikhoan != null && u.taikhoan.IndexOf(tk, StringComparison.OrdinalIgnoreCase) >= 0))
                    && (string.IsNullOrEmpty(sdt) || (u.sdt != null && u.sdt.Contains(sdt)))).ToList();

                    hienDanhSach(ketQua);
                    resetText();
                    return;
                }

                // SỬA
                else if (!string.IsNullOrEmpty(editUser))
                {
                    var u = dsUsers.FirstOrDefault(x => x.taikhoan == editUser);

                    if (u != null)
                    {
                        name.Value = u.ten;
                        username.Value = u.taikhoan;
                        password.Value = u.matkhau;
                        phone.Value = u.sdt;

                        username.Attributes["readonly"] = "readonly";
                        Session["editUser"] = u.taikhoan;
                    }
                }

                // XÓA 
                else if (!string.IsNullOrEmpty(deleteUser))
                {
                    dsUsers.RemoveAll(x => x.taikhoan == deleteUser);
                    Response.Redirect("QuanLyTaiKhoan.aspx");
                }

                // XÁC NHẬN 
                else if (action == "save")
                {

                    string ten = Request.Form["name"];
                    string tk = Request.Form["username"];
                    string mk = Request.Form["password"];
                    string sdt = Request.Form["phone"];

                    string edit = Session["editUser"] as string;

                    errName.InnerText = "";
                    errUserName.InnerText = "";
                    errPhone.InnerText = "";
                    errPassword.InnerText = "";

                    bool valid = kiemTra(ten, mk, sdt);

                    if (!valid)
                    {
                        name.Value = ten;
                        username.Value = tk;
                        password.Value = mk;
                        phone.Value = sdt;
                        return;
                    }

                    if (!string.IsNullOrEmpty(edit))
                    {
                        var u = dsUsers.FirstOrDefault(x => x.taikhoan == edit);

                        if (u != null)
                        {
                            u.ten = ten;
                            u.matkhau = mk;
                            u.sdt = sdt;
                        }

                        username.Attributes.Remove("readonly");
                        Session["editUser"] = null;
                        Application["user"] = dsUsers;
                    }
                    //Thêm mới
                    else
                    {
                        // check trùng username
                        if (dsUsers.Any(x => x.taikhoan == tk))
                        {
                            errUserName.InnerText = "Tài khoản đã tồn tại";
                            return;
                        }

                        // check trùng sdt
                        if (dsUsers.Any(x => x.sdt == sdt))
                        {
                            errPhone.InnerText = "SĐT đã tồn tại";
                            return;
                        }

                        user newUser = new user
                        {
                            ten = ten,
                            taikhoan = tk,
                            matkhau = mk,
                            sdt = sdt
                        };

                        dsUsers.Add(newUser);
                        Application["user"] = dsUsers;
                    }
                    resetText();
                }
            }

            hienDanhSach();
        }

        void hienDanhSach(List<user> dsUsers = null)
        {
            if (dsUsers == null)
                dsUsers = (List<user>)Application["user"];

            courseTable.InnerHtml = "";

            int stt = 1;

            foreach (user u in dsUsers)
            {
                string row = "<tr>";
                row += "<td>" + stt++ + "</td>";
                row += "<td>" + u.ten + "</td>";
                row += "<td>" + u.taikhoan + "</td>";
                row += "<td>**********</td>";
                row += "<td>" + u.sdt + "</td>";
                row += "<td>" + u.quequan + "</td>";

                // Sửa
                row += "<td>";
                row += "<button type='submit' name='edit' value='" + u.taikhoan + "' aria-label='Sửa tài khoản " + u.taikhoan + "'><i class='fa-regular fa-pen-to-square'></i> Sửa</button>";
                row += "</td>";

                // Xóa
                row += "<td>";
                row += "<button type='submit' name='delete' value='" + u.taikhoan + "' aria-label='Xóa tài khoản " + u.taikhoan + "' onclick='return confirm(\"Bạn có chắc muốn xóa tài khoản này?\")'><i class='fa-regular fa-trash-can'></i> Xóa</button>";
                row += "</td>";
                row += "</tr>";

                courseTable.InnerHtml += row;
            }
        }

        bool kiemTra(string ten, string matkh, string sdt)
        {
            bool isValid = true;

            if (!Regex.IsMatch(ten, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                errName.InnerText = "Họ tên chỉ được chứa chữ cái.";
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
                errPhone.InnerText = "SĐT chỉ được chứa số.";
                isValid = false;
            }
            return isValid;
        }

        void resetText()
        {
            name.Value = "";
            username.Value = "";
            password.Value = "";
            phone.Value = "";

            errName.InnerText = "";
            errUserName.InnerText = "";
            errPhone.InnerText = "";
            errPassword.InnerText = "";
        }
    }
}