<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyBaiBao.aspx.cs" Inherits="BTL.aspx.QuanLyBaiBao" %>

<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <title>Quản lý bài báo - Bóngđá+</title>
    <link rel="stylesheet" href="../css/global.css?v=2" />
    <link rel="stylesheet" href="../css/QuanLy2.css?v=5" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta charset="utf-8" />
</head>
<body>
    <form id="form1" runat="server" method="post">
        <div class="background" role="main" aria-label="Quản lý bài báo">
            <div class="header">
                <p><a href="login.aspx" aria-label="Quay lại">&#x1F860;</a></p>
                <h2>QUẢN LÝ BÀI BÁO</h2>
            </div>

            <label for="tieude">Tiêu đề</label>
            <textarea name="tieude" id="tieude" placeholder="Nhập tiêu đề" runat="server" aria-required="true"></textarea>
            <span id="errTitle" runat="server" class="error" role="alert"></span>

            <label for="tomtat">Tóm tắt</label>
            <textarea name="tomtat" id="tomtat" placeholder="Nhập tóm tắt" runat="server" aria-required="true"></textarea>
            <span id="errSummary" runat="server" class="error" role="alert"></span>

            <label for="noidung">Nội dung chính</label>
            <textarea name="noidung" id="noidung" placeholder="Nhập nội dung" runat="server" aria-required="true"></textarea>
            <span id="errContent" runat="server" class="error" role="alert"></span>

            <div class="img-group">
                <div style="flex:1">
                    <label for="anhnoibat">Ảnh nổi bật</label>
                    <input type="text" name="anhnoibat" id="anhnoibat" placeholder="Đường dẫn ảnh" runat="server" aria-required="true" />
                </div>
                <img id="previewImg" runat="server" alt="Preview ảnh" />
            </div>
            <span id="errImage" runat="server" class="error" role="alert"></span>

            <label for="theloai">Thể loại</label>
            <select name="theloai" id="theloai" runat="server" aria-required="true">
                <option value="">[ CHỌN DANH MỤC ]</option>
                <option value="1">Việt Nam</option>
                <option value="2">Champions League</option>
                <option value="3">Tây Ban Nha</option>
                <option value="4">Đức</option>
                <option value="5">Pháp</option>
                <option value="6">Ý</option>
                <option value="7">Anh</option>
            </select>
            <span id="errCategory" runat="server" class="error" role="alert"></span>

            <div class="button">
                <button class="btn" name="action" value="them">Thêm</button>
                <button class="btn" name="action" value="search">Tìm kiếm</button>
                <button class="btn" name="action" value="save">Xác nhận</button>
                <button class="btn" type="button" onclick="resetForm()">Nhập lại</button>
            </div>

            <h2>BÀI BÁO</h2>
            <div class="table-wrapper">
                <table>
                    <thead>
                        <tr>
                            <th>STT</th>
                            <th>Mã</th>
                            <th>Tiêu đề</th>
                            <th>Thể loại</th>
                            <th>Sửa</th>
                            <th>Xóa</th>
                        </tr>
                    </thead>
                    <tbody id="courseTable" runat="server"></tbody>
                </table>
            </div>
        </div>
    </form>

    <script>
        let currentBtn = null;

        document.querySelectorAll("button").forEach(btn => {
            btn.addEventListener("click", function () {
                currentBtn = this;
            });
        });

        document.getElementById("form1").addEventListener("submit", function (e) {
            let isValid = true;

            if (currentBtn && (currentBtn.name === "edit" || currentBtn.name === "delete")) {
                document.querySelectorAll(".error").forEach(e => e.innerText = "");
                return;
            }

            let tieude = document.getElementById("tieude").value;
            let tomtat = document.getElementById("tomtat").value;
            let noidung = document.getElementById("noidung").value;
            let anhnoibat = document.getElementById("anhnoibat").value;
            let theloai = document.getElementById("theloai").value;

            document.getElementById("errTitle").innerText = "";
            document.getElementById("errSummary").innerText = "";
            document.getElementById("errContent").innerText = "";
            document.getElementById("errImage").innerText = "";
            document.getElementById("errCategory").innerText = "";

            if (tieude === "") {
                document.getElementById("errTitle").innerText = "Tiêu đề không được để trống";
                isValid = false;
            }
            if (tomtat === "") {
                document.getElementById("errSummary").innerText = "Phần tóm tắt không được để trống";
                isValid = false;
            }
            if (noidung === "") {
                document.getElementById("errContent").innerText = "Phần nội dung không được để trống";
                isValid = false;
            }
            if (anhnoibat === "") {
                document.getElementById("errImage").innerText = "Phải chèn đúng đường link ảnh";
                isValid = false;
            }
            if (theloai === "") {
                document.getElementById("errCategory").innerText = "Phải chọn một thể loại";
                isValid = false;
            }

            if (!isValid) e.preventDefault();
        });

        function resetForm() {
            document.getElementById("form1").reset();
            document.querySelectorAll(".error").forEach(e => e.innerText = "");
        }

        // Image preview
        const inputImg = document.getElementById("anhnoibat");
        const preview = document.getElementById("previewImg");

        inputImg.addEventListener("input", function () {
            let url = inputImg.value.trim();
            if (url === "") {
                preview.style.display = "none";
                preview.src = "";
                return;
            }
            preview.src = url;
            preview.style.display = "block";
        });

        preview.onerror = function () {
            preview.style.display = "none";
        };
    </script>
</body>
</html>
