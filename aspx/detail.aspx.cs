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
                <p class='type'>
                    <a href='home.aspx'><i class='fa-solid fa-house'></i></a>
                    <a href='home.aspx?theloai={bai.theloai}'><span> / {ten}</span></a>
                </p>
                <h1 class='title'>{bai.tieude}</h1>
                <p class='date'>{bai.ngaydang:dd/MM/yyyy}</p>";

            string text = "";
            text += "<p>" + bai.tomtat + "</p>";
            text += "<img src='" + bai.anhnoibat + "' />";
            text += "<textarea readonly class='text'>" + bai.noidung + "</textarea>";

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
                <div class='grid-item'>
                    <a href='detail.aspx?mabaibao={a.mabaibao}'>
                        <img src='{a.anhnoibat}' />

                        <div class='content'>
                            <p class='date'>{a.ngaydang:dd/MM/yyyy}</p>
                            <span class='title'>{a.tieude}</span>
                        </div>
                    </a>
                </div>";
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
                <div class='grid-item'>
                    <a href='detail.aspx?mabaibao={a.mabaibao}'>
                        <img src='{a.anhnoibat}' />

                        <div class='content'>
                            <p class='date'>{a.ngaydang:dd/MM/yyyy}</p>
                            <span class='title'>{a.tieude}</span>
                        </div>
                    </a>
                </div>";
            }
        }
    }
}