<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="detail.aspx.cs" Inherits="BTL.aspx.detail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Nội dung</title>
    <link rel="stylesheet" href="../css/detail.css?v=8" />
    <link rel="stylesheet" href="../fonts/fontawesome-free-7.2.0/fontawesome-free-7.2.0-web/css/all.min.css" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
</head>
<body>
    <form id="form1" runat="server" method="post">
        <div>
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
            </div>

            <hr />

            <div class="header">
                <div class="top" runat="server" id="top"></div>
            </div>



            <div class="container">
                <!-- QUẢNG CÁO -->
                <div class="ads">
                    <img src="../image/quangcao.jpg" alt="quảng cáo" />
                </div>
                <div id="content" name="content" runat="server"></div>

                <h2>TIN LIÊN QUAN</h2>
                <div id="relate" name="relate" runat="server" class="relate"></div>

                <h2>TIN MỚI NHẤT</h2>
                <div id="list" name="list" runat="server" class="list"></div>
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
                <img src="../image/quangcao4.jpg" alt="quảng cáo" />
            </div>
        </div>
    </form>
</body>
<script>
    window.addEventListener('DOMContentLoaded', (event) => {
        const textareas = document.querySelectorAll('.text');
        textareas.forEach(textarea => {
            textarea.style.height = 'auto';
            textarea.style.height = textarea.scrollHeight + 'px';
        });
    });

    document.getElementById("closeAds").onclick = function () {
        document.getElementById("adsFixed").style.display = "none";
    };
</script>
</html>
