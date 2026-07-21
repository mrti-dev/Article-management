<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="BTL.aspx.home" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <title>Trang chủ - Bóngđá+</title>
    <link rel="stylesheet" href="../css/global.css?v=2" />
    <link rel="stylesheet" href="../css/home.css?v=14" />
    <link rel="stylesheet" href="../fonts/fontawesome-free-7.2.0/fontawesome-free-7.2.0-web/css/all.min.css" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta charset="utf-8" />
</head>
<body>
    <form id="form1" runat="server" method="post">
        <header class="header">
            <div class="top">
                <div class="logo">
                    <h1>Bóngđá+</h1>
                </div>
                <div class="user" role="navigation" aria-label="User menu">
                    <a href="login.aspx" class="btn-login" aria-label="Đăng nhập">Đăng nhập</a>
                    <a href="register.aspx" aria-label="Đăng ký">Đăng ký</a>
                </div>
            </div>
        </header>

        <nav class="navbar" role="navigation" aria-label="Main navigation">
            <button class="hamburger" id="hamburger" aria-label="Toggle menu" type="button">
                <span></span>
                <span></span>
                <span></span>
            </button>
            <ul class="menu" role="menubar">
                <li role="none"><a href="home.aspx" role="menuitem" aria-label="Trang chủ"><i class="fa-solid fa-house"></i></a></li>
                <li role="none"><a href="home.aspx?theloai=1" role="menuitem">Việt Nam</a></li>
                <li role="none"><a href="home.aspx?theloai=2" role="menuitem">Champions League</a></li>
                <li role="none"><a href="home.aspx?theloai=3" role="menuitem">Tây Ban Nha</a></li>
                <li role="none"><a href="home.aspx?theloai=4" role="menuitem">Đức</a></li>
                <li role="none"><a href="home.aspx?theloai=5" role="menuitem">Pháp</a></li>
                <li role="none"><a href="home.aspx?theloai=6" role="menuitem">Italia</a></li>
                <li role="none"><a href="home.aspx?theloai=7" role="menuitem">Anh</a></li>
                <li role="none"><a href="home.aspx?theloai=8" role="menuitem">Bài viết yêu thích</a></li>
            </ul>
            <div class="search" role="search">
                <input type="text" id="search" name="search" placeholder="Tìm kiếm..." runat="server" aria-label="Tìm kiếm bài viết" />
            </div>
        </nav>

        <div class="mobile-menu-overlay" id="mobileOverlay"></div>
        <nav class="mobile-menu" id="mobileMenu" role="navigation" aria-label="Mobile navigation">
            <div class="mobile-menu-header">
                <h2>Bóngđá+</h2>
                <button class="mobile-menu-close" id="mobileMenuClose" aria-label="Đóng menu">&times;</button>
            </div>
            <ul class="mobile-menu-list">
                <li><a href="home.aspx"><i class="fa-solid fa-house"></i> Trang chủ</a></li>
                <li><a href="home.aspx?theloai=1">Việt Nam</a></li>
                <li><a href="home.aspx?theloai=2">Champions League</a></li>
                <li><a href="home.aspx?theloai=3">Tây Ban Nha</a></li>
                <li><a href="home.aspx?theloai=4">Đức</a></li>
                <li><a href="home.aspx?theloai=5">Pháp</a></li>
                <li><a href="home.aspx?theloai=6">Italia</a></li>
                <li><a href="home.aspx?theloai=7">Anh</a></li>
                <li><a href="home.aspx?theloai=8"><i class="fa-regular fa-heart"></i> Bài viết yêu thích</a></li>
                <li><a href="login.aspx"><i class="fa-regular fa-user"></i> Đăng nhập</a></li>
                <li><a href="register.aspx"><i class="fa-regular fa-user-plus"></i> Đăng ký</a></li>
            </ul>
        </nav>

        <div class="container" id="container" runat="server">
            <h2>TIN MỚI</h2>

            <div class="top-news">
                <div id="featured" runat="server" class="featured-left"></div>
                <div id="topRight" runat="server" class="featured-right"></div>
            </div>

            <div class="ads">
                <img src="../image/quangcao.jpg" alt="quảng cáo" />
            </div>

            <h2>TIN NỔI BẬT</h2>

            <div id="articleList" runat="server" class="article-grid"></div>

            <div class="ads">
                <img src="../image/quangcao.jpg" alt="quảng cáo" />
            </div>

            <div id="Div2" runat="server" class="category"></div>
        </div>

        <footer class="footer" role="contentinfo">
            <hr />
            <div class="footer_heading">
                <div class="row">
                    <div class="caption">TẠP CHÍ BÓNG ĐÁ ĐIỆN TỬ</div>
                    <div class="license">
                        <p>Giấy phép số 48/GP-BTTTT cấp ngày 05/02/2026</p>
                        <p>Phụ trách toà soạn: <b>Nguyễn Văn A</b></p>
                    </div>
                    <div class="follow">
                        <ul>
                            <li class="info">Thông tin theo dõi</li>
                            <li>
                                <a class="footer-item__link" href="#" target="_blank" rel="nofollow" aria-label="Facebook">
                                    <i class="fa-brands fa-facebook"></i>
                                </a>
                            </li>
                            <li>
                                <a class="footer-item__link" href="#" target="_blank" rel="nofollow" aria-label="Youtube">
                                    <i class="fa-brands fa-youtube"></i>
                                </a>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
            <hr />
            <div class="footer_bottom">
                <p class="footer_text">Copyright &copy; 2026 by students of Hanoi Open University</p>
            </div>
        </footer>

        <div class="ads-fixed" id="adsFixed">
            <span class="close-btn" id="closeAds" onclick="document.getElementById('adsFixed').style.display='none'; sessionStorage.setItem('adsClosed','true');">&times;</span>
            <img src="../image/quangcao3.jpg" alt="quảng cáo" />
        </div>
    </form>

    <script>
        if (sessionStorage.getItem("adsClosed") === "true") {
            document.getElementById("adsFixed").style.display = "none";
        }

        // Active menu
        const params = new URLSearchParams(window.location.search);
        const tl = params.get("theloai");

        document.querySelectorAll(".menu a").forEach(a => {
            if (a.href.includes("theloai=" + tl)) {
                a.classList.add("active");
            }
        });

        document.querySelectorAll(".mobile-menu-list a").forEach(a => {
            if (a.href.includes("theloai=" + tl)) {
                a.classList.add("active");
            }
        });

        // Favorite toggle
        document.addEventListener("click", function (e) {
            const btn = e.target.closest(".save");
            if (!btn) return;
            const icon = btn.querySelector("i");
            icon.classList.toggle("fa-regular");
            icon.classList.toggle("fa-solid");
        });
        };

        // Mobile menu
        const hamburger = document.getElementById("hamburger");
        const mobileMenu = document.getElementById("mobileMenu");
        const mobileOverlay = document.getElementById("mobileOverlay");
        const mobileMenuClose = document.getElementById("mobileMenuClose");

        function openMenu() {
            hamburger.classList.add("active");
            mobileMenu.classList.add("open");
            mobileOverlay.classList.add("open");
            document.body.style.overflow = "hidden";
        }

        function closeMenu() {
            hamburger.classList.remove("active");
            mobileMenu.classList.remove("open");
            mobileOverlay.classList.remove("open");
            document.body.style.overflow = "";
        }

        hamburger.addEventListener("click", openMenu);
        mobileMenuClose.addEventListener("click", closeMenu);
        mobileOverlay.addEventListener("click", closeMenu);

        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape" && mobileMenu.classList.contains("open")) {
                closeMenu();
            }
        });
    </script>
</body>
</html>
