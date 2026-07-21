<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="BTL.aspx.home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang chủ</title>
    <link rel="stylesheet" href="../css/home.css?v=13" />
    <link rel="stylesheet" href="../fonts/fontawesome-free-7.2.0/fontawesome-free-7.2.0-web/css/all.min.css" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
</head>
<body>
    <form id="form1" runat="server" method="post">

        <div class="header">
            <!-- top -->
            <div class="top">

                <div class="logo">
                    <h1>Bóngđá+</h1>
                </div>

                <div class="user">
                    <a href="login.aspx">Đăng nhập</a>
                    <a href="register.aspx">Đăng ký</a>
                </div>
            </div>
        </div>

        <!-- menu -->
        <div class="navbar">
            <ul class="menu">
                <li><a href="home.aspx"><i class="fa-solid fa-house"></i></a></li>
                <li><a href="home.aspx?theloai=1">Việt Nam</a></li>
                <li><a href="home.aspx?theloai=2">Champions League</a></li>
                <li><a href="home.aspx?theloai=3">Tây Ban Nha</a></li>
                <li><a href="home.aspx?theloai=4">Đức</a></li>
                <li><a href="home.aspx?theloai=5">Pháp</a></li>
                <li><a href="home.aspx?theloai=6">Italia</a></li>
                <li><a href="home.aspx?theloai=7">Anh</a></li>
                <li><a href="home.aspx?theloai=8">Bài viết yêu thích</a></li>
            </ul>

            <div class="search">
                <input type="text" id="search" name="search" placeholder="Tìm kiếm" runat="server" />
            </div>
        </div>
        <hr />

        <div class="container" id="container" runat="server">
            <h2>TIN MỚI</h2>

            <!-- TOP NEWS -->
            <div class="top-news">
                <div id="featured" runat="server" class="featured-left"></div>
                <div id="topRight" runat="server" class="featured-right"></div>
            </div>

            <!-- QUẢNG CÁO -->
            <div class="ads">
                <img src="../image/quangcao.jpg" alt="quảng cáo" />
            </div>

            <h2>TIN NỔI BẬT</h2>

            <!-- DANH SÁCH -->
            <div id="articleList" runat="server" class="article-grid"></div>

            <!-- QUẢNG CÁO -->
            <div class="ads">
                <img src="../image/quangcao.jpg" alt="quảng cáo" />
            </div>

            <!-- DANH MỤC -->
            <div id="Div2" runat="server" class="category"></div>

        </div>

        <div class="footer">
            <hr />
            <div class="footer_heading">
                <div class="row">
                    <div class="caption">TẠP CHÍ BÓNG ĐÁ ĐIỆN TỬ</div>
                    <div class="license">
                        <p>Giấy phép số 48/GP-BTTTT cấp ngày 05/02/2026</p>
                        <p>Phụ trách toàn soạn: <b>Nguyễn Văn A</b></p>
                    </div>
                    <div class="follow">
                        <ul>
                            <li class="info">Thông tin theo dõi</li>
                            <li>
                                <a class="footer-item__link" href="#" target="_blank" rel="nofollow"></a>
                            </li>
                            <li>
                                <a class="footer-item__link" href="#" target="_blank" rel="nofollow">
                                    <i class="fa-brands fa-facebook"></i>
                                </a>
                            </li>
                            <li>
                                <a class="footer-item__link" href="#" target="_blank" rel="nofollow">
                                    <i class="fa-brands fa-youtube"></i>
                                </a>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
            <hr />
            <div class="footer_bottom">
                <p class="footer_text">Copyright © 2026 by students of Hanoi Open University</p>
            </div>
        </div>

        <div class="ads-fixed" id="adsFixed">
            <span class="close-btn" id="closeAds">×</span>
            <img src="../image/quangcao3.jpg" alt="quảng cáo" />
        </div>
    </form>
</body>
<script>
    const params = new URLSearchParams(window.location.search);
    const tl = params.get("theloai");

    document.querySelectorAll(".menu a").forEach(a => {
        if (a.href.includes("theloai=" + tl)) {
            a.classList.add("active");
        }
    });

    //XU LY YEU THICH
    document.addEventListener("click", function (e) {
        const btn = e.target.closest(".save");
        if (!btn) return;

        const icon = btn.querySelector("i");

        icon.classList.toggle("fa-regular");
        icon.classList.toggle("fa-solid");
    });

    document.getElementById("closeAds").onclick = function () {
        document.getElementById("adsFixed").style.display = "none";
    };
</script>
</html>
