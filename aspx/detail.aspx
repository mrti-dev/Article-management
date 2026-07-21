<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="detail.aspx.cs" Inherits="BTL.aspx.detail" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <title>Nội dung - Bóngđá+</title>
    <link rel="stylesheet" href="../css/global.css?v=2" />
    <link rel="stylesheet" href="../css/detail.css?v=9" />
    <link rel="stylesheet" href="../fonts/fontawesome-free-7.2.0/fontawesome-free-7.2.0-web/css/all.min.css" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta charset="utf-8" />
</head>
<body>
    <form id="form1" runat="server" method="post">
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

        <div class="header">
            <div class="top" runat="server" id="top"></div>
        </div>

        <div class="container">
            <div class="ads">
                <img src="../image/quangcao.jpg" alt="quảng cáo" />
            </div>
            <div id="content" name="content" runat="server"></div>

            <h2>TIN LIÊN QUAN</h2>
            <div id="relate" name="relate" runat="server" class="relate"></div>

            <h2>TIN MỚI NHẤT</h2>
            <div id="list" name="list" runat="server" class="list"></div>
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
            <span class="close-btn" id="closeAds">×</span>
            <img src="../image/quangcao4.jpg" alt="quảng cáo" />
        </div>
    </form>

    <script>
        // Close ads - persist per session
        if (sessionStorage.getItem("adsClosed") === "true") {
            document.getElementById("adsFixed").style.display = "none";
        }
        document.getElementById("closeAds").onclick = function () {
            document.getElementById("adsFixed").style.display = "none";
            sessionStorage.setItem("adsClosed", "true");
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
