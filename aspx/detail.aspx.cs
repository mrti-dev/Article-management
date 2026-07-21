using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTL.aspx
{
    public partial class detail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            List<article> dsArticle = (List<article>)Application["article"];

            if (dsArticle == null)
            {
                Response.Redirect("home.aspx");
                return;
            }

            string mabaibao = Request.QueryString["mabaibao"];

            int id;
            if (string.IsNullOrEmpty(mabaibao) || !int.TryParse(mabaibao, out id))
            {
                Response.Redirect("home.aspx");
                return;
            }

            var bai = dsArticle.FirstOrDefault(x => x.mabaibao == id);

            if (bai == null)
            {
                Response.Redirect("home.aspx");
                return;
            }

            string ten = "";
            switch (bai.theloai)
            {
                case 1: ten = "Việt Nam"; break;
                case 2: ten = "Champions League"; break;
                case 3: ten = "Tây Ban Nha"; break;
                case 4: ten = "Đức"; break;
                case 5: ten = "Pháp"; break;
                case 6: ten = "Ý"; break;
                case 7: ten = "Anh"; break;
            }

            top.InnerHtml = $@"
                <nav class='breadcrumb' aria-label='Breadcrumb'>
                    <a href='home.aspx'><i class='fa-solid fa-house'></i> Trang chủ</a>
                    <span class='separator'>/</span>
                    <a href='home.aspx?theloai={bai.theloai}'>{ten}</a>
                </nav>";

            string text = "";
            text += "<h1 class='title'>" + bai.tieude + "</h1>";
            text += "<time class='date' datetime='" + bai.ngaydang.ToString("yyyy-MM-dd") + "'>" + bai.ngaydang.ToString("dd/MM/yyyy") + "</time>";
            text += "<p>" + bai.tomtat + "</p>";
            text += "<figure><img src='" + bai.anhnoibat + "' alt='" + bai.tieude + "' loading='lazy' /></figure>";
            text += "<div class='text' aria-label='Nội dung bài viết'>" + bai.noidung + "</div>";

            content.InnerHtml = text;
            hienLienQuan(bai.theloai);
            hien8BaiMoiNhat();
        }

        void hienLienQuan(int theloai)
        {
            List<article> ds = (List<article>)Application["article"];
            if (ds == null) return;

            var list = ds.Where(x => x.theloai == theloai).OrderByDescending(x => x.ngaydang).ThenByDescending(x => x.mabaibao).Take(4).ToList();

            relate.InnerHtml = "";

            foreach (var a in list)
            {

                relate.InnerHtml += $@"
                <article class='grid-item'>
                    <a href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                        <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />

                        <div class='content'>
                            <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                            <span class='title'>{a.tieude}</span>
                        </div>
                    </a>
                </article>";
            }
        }

        void hien8BaiMoiNhat()
        {
            List<article> ds = (List<article>)Application["article"];
            if (ds == null) return;


            var top8 = ds
                .OrderByDescending(x => x.ngaydang)
                .ThenByDescending(x => x.mabaibao)
                .Take(8)
                .ToList();

            List<int> favorites = (List<int>)Session["favoriteIds"] ?? new List<int>();

            list.InnerHtml = "";

            foreach (var a in top8)
            {

                list.InnerHtml += $@"
                <article class='grid-item'>
                    <a href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                        <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />

                        <div class='content'>
                            <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                            <span class='title'>{a.tieude}</span>
                        </div>
                    </a>
                </article>";
            }
        }
    }
}