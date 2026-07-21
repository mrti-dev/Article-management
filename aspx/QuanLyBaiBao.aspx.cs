using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace BTL.aspx
{
    public partial class QuanLyBaiBao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            List<article> dsArticle = (List<article>)Application["article"];
            if (dsArticle == null)
            {
                dsArticle = new List<article>();
                Application["article"] = dsArticle;
            }

            if (IsPostBack)
            {
                string edit = Request.Form["edit"];
                string delete = Request.Form["delete"];
                string action = Request.Form["action"];

                // Tìm
                if (action == "search")
                {
                    string tieude = Request.Form["tieude"];
                    string tomtat = Request.Form["tomtat"];
                    string noidung = Request.Form["noidung"];
                    string anh = Request.Form["anhnoibat"];

                    int theloai = 0;
                    int.TryParse(Request.Form["theloai"], out theloai);

                    var ketQua = dsArticle.Where(u =>
                        // Tiêu đề
                        (string.IsNullOrEmpty(tieude) ||
                            (u.tieude != null && u.tieude.IndexOf(tieude, StringComparison.OrdinalIgnoreCase) >= 0))

                        // Tóm tắt
                        && (string.IsNullOrEmpty(tomtat) ||
                            (u.tomtat != null && u.tomtat.IndexOf(tomtat, StringComparison.OrdinalIgnoreCase) >= 0))

                        // Nội dung
                        && (string.IsNullOrEmpty(noidung) ||
                            (u.noidung != null && u.noidung.IndexOf(noidung, StringComparison.OrdinalIgnoreCase) >= 0))

                        // Ảnh
                        && (string.IsNullOrEmpty(anh) ||
                            (u.anhnoibat != null && u.anhnoibat.IndexOf(anh, StringComparison.OrdinalIgnoreCase) >= 0))

                        // Thể loại
                        && (theloai == 0 || u.theloai == theloai)
                    ).ToList();

                    hienDanhSach(ketQua);

                    return;
                }
                // Sửa
                if (!string.IsNullOrEmpty(edit))
                {
                    int id;
                    int.TryParse(edit, out id);
                    var u = dsArticle.FirstOrDefault(x => x.mabaibao == id);

                    if (u != null)
                    {
                        tieude.Value = u.tieude;
                        tomtat.Value = u.tomtat;
                        noidung.Value = u.noidung;
                        anhnoibat.Value = u.anhnoibat;
                        theloai.Value = u.theloai.ToString();

                        previewImg.Attributes["src"] = u.anhnoibat;
                        previewImg.Style["display"] = "block";

                        Session["edit"] = id;
                    }
                }
                //Xóa
                else if (!string.IsNullOrEmpty(delete))
                {
                    int id;
                    if (int.TryParse(delete, out id))
                    {
                        dsArticle.RemoveAll(a => a.mabaibao == id);
                        Application["article"] = dsArticle;
                    }
                    Response.Redirect("QuanLyBaiBao.aspx");
                }
                //Xác nhận
                else if (action == "save")
                {
                    if (Session["edit"] == null) return;
                    string td = Request.Form["tieude"];
                    string tt = Request.Form["tomtat"];
                    string nd = Request.Form["noidung"];
                    string anh = Request.Form["anhnoibat"];
                    string tl = Request.Form["theloai"];

                    bool valid = kiemTra(td, nd, tt, anh, tl);

                    if (!valid)
                    {
                        // giữ lại dữ liệu nếu sai
                        tieude.Value = td;
                        tomtat.Value = tt;
                        noidung.Value = nd;
                        anhnoibat.Value = anh;
                        theloai.Value = tl;
                        return;
                    }

                    string editKey = Session["edit"]?.ToString();

                    if (!string.IsNullOrEmpty(editKey))
                    {
                        int id = int.Parse(editKey);
                        var u = dsArticle.FirstOrDefault(x => x.mabaibao == id);

                        if (u != null)
                        {
                            u.tieude = td;
                            u.tomtat = tt;
                            u.noidung = nd;
                            u.anhnoibat = anh;
                            u.theloai = int.Parse(tl);
                            u.ngaydang = DateTime.Now.Date;

                            previewImg.Attributes["src"] = "";
                            previewImg.Style["display"] = "none";
                        }

                        Session["edit"] = null;
                        Application["article"] = dsArticle;
                    }

                    resetText();
                    return;
                }

                // Thêm
                else if (action == "them")
                {
                    if (Session["edit"] != null)
                    {
                        return;//nếu đang sửa thì không làm gì ở nút thêm
                    }

                    string td = Request.Form["tieude"];
                    string tt = Request.Form["tomtat"];
                    string nd = Request.Form["noidung"];
                    string anh = Request.Form["anhnoibat"];
                    string tl = Request.Form["theloai"];

                    int id;
                    int.TryParse(tl, out id);

                    bool valid = kiemTra(td, nd, tt, anh, tl);

                    if (!valid)
                    {
                        tieude.Value = td;
                        tomtat.Value = tt;
                        noidung.Value = nd;
                        anhnoibat.Value = anh;
                        theloai.Value = tl;
                        return;
                    }

                    int newId = 1;
                    if (dsArticle.Count > 0)
                    {
                        newId = dsArticle.Max(a => a.mabaibao) + 1;
                    }

                    // Tạo bài báo mới
                    article newArticle = new article
                    {
                        mabaibao = newId,
                        tieude = td,
                        tomtat = tt,
                        noidung = nd,
                        anhnoibat = anh,
                        theloai = id,
                        ngaydang = DateTime.Now.Date,
                    };

                    dsArticle.Add(newArticle);

                    Application["article"] = dsArticle;

                    resetText();

                    Response.Redirect("QuanLyBaiBao.aspx");
                }
            }

            hienDanhSach();
        }
        void hienDanhSach(List<article> dsArticle = null)
        {
            if (dsArticle == null)
                dsArticle = (List<article>)Application["article"];

            courseTable.InnerHtml = "";

            int stt = 1;

            foreach (article u in dsArticle)
            {
                string row = "<tr>";
                row += "<td>" + stt++ + "</td>";
                row += "<td> MB" + u.mabaibao + "</td>";
                row += "<td style='text-align: left;'>" + u.tieude + "</td>";
                row += "<td>" + getTenTheLoai(u.theloai) + "</td>";

                //NÚT SỬA 
                row += "<td>";
                row += "<button type='submit' name='edit' value='" + u.mabaibao + "' aria-label='Sửa bài viết MB" + u.mabaibao + "'><i class='fa-regular fa-pen-to-square'></i> Sửa</button>";
                row += "</td>";

                //NÚT XÓA
                row += "<td>";
                row += "<button type='submit' name='delete' value='" + u.mabaibao + "' aria-label='Xóa bài viết MB" + u.mabaibao + "' onclick='return confirm(\"Bạn có chắc muốn xóa bài viết này?\")'><i class='fa-regular fa-trash-can'></i> Xóa</button>";
                row += "</td>";
                row += "</tr>";

                courseTable.InnerHtml += row;
            }
        }

        string getTenTheLoai(int value)
        {
            switch (value)
            {
                case 1: return "Việt Nam";
                case 2: return "Champions League";
                case 3: return "Tây Ban Nha";
                case 4: return "Đức";
                case 5: return "Pháp";
                case 6: return "Ý";
                case 7: return "Anh";
                default: return "";
            }
        }

        bool kiemTra(string tieude, string noidung, string tomtat, string anh, string theloai)
        {
            errTitle.InnerText = "";
            errSummary.InnerText = "";
            errContent.InnerText = "";
            errImage.InnerText = "";
            errCategory.InnerText = "";

            bool isValid = true;


            // Tiêu đề
            if (string.IsNullOrWhiteSpace(tieude))
            {
                errTitle.InnerText = "Tiêu đề không được để trống";
                isValid = false;
            }

            // Tóm tắt
            if (string.IsNullOrWhiteSpace(tomtat))
            {
                errSummary.InnerText = "Phần tóm tắt không được để trống";
                isValid = false;
            }

            // Nội dung
            if (string.IsNullOrWhiteSpace(noidung))
            {
                errContent.InnerText = "Phần nội dung không được để trống";
                isValid = false;
            }

            // Ảnh
            if (string.IsNullOrWhiteSpace(anh))
            {
                errImage.InnerText = "Phải chèn đúng đường link ảnh";
                isValid = false;
            }

            // Thể loại
            if (string.IsNullOrWhiteSpace(theloai))
            {
                errCategory.InnerText = "Phải chọn một thể loại";
                isValid = false;
            }

            return isValid;
        }

        void resetText()
        {
            tieude.Value = "";
            tomtat.Value = "";
            noidung.Value = "";
            anhnoibat.Value = "";
            theloai.Value = "";

            errTitle.InnerText = "";
            errCategory.InnerText = "";
            errContent.InnerText = "";
            errImage.InnerText = "";
            errSummary.InnerText = "";
        }
    }
}