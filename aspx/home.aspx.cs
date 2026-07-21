using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace BTL.aspx
{
    public partial class home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["favoriteIds"] == null)
            {
                Session["favoriteIds"] = new List<int>();
            }

            List<article> ds = (List<article>)Application["article"];
            if (ds == null) return;

            int theloai = 0;
            int.TryParse(Request.QueryString["theloai"], out theloai);

            if (Request.HttpMethod == "POST")
            {
                string saveId = Request.Form["save"];
                string keyword = Request.Form["search"];

                if (!string.IsNullOrEmpty(saveId))
                {
                    int id = int.Parse(saveId);
                    List<int> favorites = (List<int>)Session["favoriteIds"];

                    if (favorites.Contains(id)) favorites.Remove(id);
                    else favorites.Add(id);

                    Session["favoriteIds"] = favorites;
                }

                //tìm kiếm
                if (!string.IsNullOrEmpty(keyword))
                {
                    var ketQua = ds.Where(a =>
                        a.tieude != null &&
                        a.tieude.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                    ).ToList();

                    hienKetqua(ketQua);
                    search.Value = "";
                    return;
                }
            }

            // Lọc cho Tab "Bài viết yêu thích"
            if (theloai == 8)
            {
                List<int> favorites = (List<int>)Session["favoriteIds"];
                var bYT = ds.Where(a => favorites.Contains(a.mabaibao)).ToList();
                hienDanhMuc(bYT);
                return;
            }

            // Lọc cho các Tab còn lại
            if (theloai != 0)
            {
                var ketQua = ds.Where(a => a.theloai == theloai).ToList();
                hienDanhMuc(ketQua);
                return;
            }

            hienBaiBao();
            hienTheoDanhMuc(ds);
        }

        void hienDanhMuc(List<article> ds)
        {
            if (ds == null) return;

            List<int> favorites = (List<int>)Session["favoriteIds"] ?? new List<int>();

            // clear các vùng khác (tránh đè UI)
            container.InnerHtml = "";
            featured.InnerHtml = "";
            topRight.InnerHtml = "";
            articleList.InnerHtml = "";
            Div2.InnerHtml = "";

            if (ds.Count == 0)
            {
                container.InnerHtml += "<h2>Chưa có bài viết</h2>";
                return;
            }

            // tên danh mục
            int theloai = ds.First().theloai;
            string ten = "";
            switch (theloai)
            {
                case 1: ten = "Việt Nam"; break;
                case 2: ten = "Champions League"; break;
                case 3: ten = "Tây Ban Nha"; break;
                case 4: ten = "Đức"; break;
                case 5: ten = "Pháp"; break;
                case 6: ten = "Ý"; break;
                case 7: ten = "Anh"; break;
            }

            container.InnerHtml += $"<h2>{ten}</h2>";

            foreach (var a in ds.OrderByDescending(x => x.ngaydang))
            {
                bool isFav = favorites.Contains(a.mabaibao);
                string heart = isFav ? "fa-solid" : "fa-regular";

                container.InnerHtml += $@"
                <article class='article-item'>
                    <a class='title' href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                        <div class='article-img'>
                            <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />
                        </div>

                        <div class='article-content'>
                            <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                            <span>{a.tieude}</span>
                        </div>
                    </a>

                    <div class='save'>
                        <button class='save' type='submit' name='save' value='{a.mabaibao}' aria-label='Yêu thích bài viết'>
                            <i class='{heart} fa-heart'></i>
                        </button>
                    </div>
                </article>";
            }
        }

        void hienKetqua(List<article> ds)
        {
            if (ds == null) return;

            List<int> favorites = (List<int>)Session["favoriteIds"] ?? new List<int>();

            container.InnerHtml = "";

            // Tiêu đề kết quả
            container.InnerHtml += $"<h2>Kết quả tìm kiếm</h2>";

            if (ds.Count == 0)
            {
                container.InnerHtml += "<p>Không tìm thấy bài viết phù hợp</p>";
                return;
            }

            foreach (var a in ds)
            {
                bool isFav = favorites.Contains(a.mabaibao);
                string heart = isFav ? "fa-solid" : "fa-regular";

                container.InnerHtml += $@"
                <article class='article-item'>
                    <a class='title' href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                        <div class='article-img'>
                            <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />
                        </div>

                        <div class='article-content'>
                            <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                            <span>{a.tieude}</span>
                        </div>
                    </a>

                    <div class='save'>
                        <button class='save' type='submit' name='save' value='{a.mabaibao}' aria-label='Yêu thích bài viết'>
                            <i class='{heart} fa-heart'></i>
                        </button>
                    </div>
                </article>";
            }
        }

        void hienBaiBao(List<article> ds = null)
        {
            if (ds == null)
                ds = ((List<article>)Application["article"])
                     .OrderByDescending(x => x.mabaibao)
                     .ToList();

            List<int> favorites = (List<int>)Session["favoriteIds"] ?? new List<int>();

            featured.InnerHtml = "";
            topRight.InnerHtml = "";
            articleList.InnerHtml = "";

            if (ds.Count == 0) return;

            //TIN NỔI BẬT (TRÁI)
            var first = ds[0];

                featured.InnerHtml = $@"
            <article class='featured-item'>
                <a href='detail.aspx?mabaibao={first.mabaibao}' class='title' aria-label='Đọc bài: {first.tieude}'>
                    <img src='{first.anhnoibat}' alt='{first.tieude}' loading='lazy' />
                    <div class='content'>
                        <time class='date' datetime='{first.ngaydang:yyyy-MM-dd}'>{first.ngaydang:dd/MM/yyyy}</time>
                        <span>{first.tieude}</span>
                    </div>
                </a>
            </article>";

            //TIN BÊN PHẢI 
            foreach (var a in ds.Skip(1).Take(4))
            {
                topRight.InnerHtml += $@"
                <article class='small-item'>
                    <a href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                        <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />
                        <div>
                            <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                            <span>{a.tieude}</span>
                        </div>
                    </a>
                </article>";
            }

            // GRID 2x2 
            foreach (var a in ds.Skip(4).Take(6))
            {
                bool isFavF = favorites.Contains(a.mabaibao);
                string heartF = isFavF ? "fa-solid" : "fa-regular";

                articleList.InnerHtml += $@"
                <article class='grid-item'>
                    <a href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                        <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />
                        <div>
                            <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                            <span>{a.tieude}</span>
                        </div>
                    </a>
                <div class='save'>
                    <button class='save' type='submit' name='save' value='{a.mabaibao}' aria-label='Yêu thích bài viết'>
                        <i class='{heartF} fa-heart'></i>
                    </button>
                </div>
                </article>";
            }
        }

        void hienTheoDanhMuc(List<article> ds)
        {
            var grouped = ds.Where(a => a.theloai >= 1 && a.theloai <= 4).GroupBy(a => a.theloai);

            List<int> favorites = (List<int>)Session["favoriteIds"] ?? new List<int>();

            Div2.InnerHtml = "";

            foreach (var group in grouped)
            {
                string ten = "";
                switch (group.Key)
                {
                    case 1: ten = "Việt Nam"; break;
                    case 2: ten = "Champions League"; break;
                    case 3: ten = "Tây Ban Nha"; break;
                    case 4: ten = "Đức"; break;
                }
                // Tiêu đề danh mục
                Div2.InnerHtml += "<div class='category-block'>";
                Div2.InnerHtml += $"<h3 class='category-title'>{ten}</h3>";
                Div2.InnerHtml += "<div class='category-list'>";

                // Lấy 2 bài đầu
                var items = group.Take(2).ToList();

                for (int i = 0; i < 2; i++)
                {
                    if (i < items.Count)
                    {
                        var a = items[i];
                        bool isFav = favorites.Contains(a.mabaibao);
                        string heart = isFav ? "fa-solid" : "fa-regular";

                        Div2.InnerHtml += $@"
                        <div class='category-item'>
                            <a href='detail.aspx?mabaibao={a.mabaibao}' aria-label='Đọc bài: {a.tieude}'>
                                <img src='{a.anhnoibat}' alt='{a.tieude}' loading='lazy' />

                                <div class='content'>
                                    <time class='date' datetime='{a.ngaydang:yyyy-MM-dd}'>{a.ngaydang:dd/MM/yyyy}</time>
                                    <span>{a.tieude}</span>
                                </div>
                            </a>
                            <div class='save'>
                                <button class='save' type='submit' name='save' value='{a.mabaibao}' aria-label='Yêu thích bài viết'>
                                    <i class='{heart} fa-heart'></i>
                                </button>
                            </div>
                        </div>";
                    }
                    else
                    {
                        // Ô trống
                        Div2.InnerHtml += "<div class='category-item empty'>Chưa có bài</div>";
                    }
                }
                Div2.InnerHtml += "</div></div>";
            }
        }
    }
}