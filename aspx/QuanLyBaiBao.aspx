<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyBaiBao.aspx.cs" Inherits="BTL.aspx.QuanLyBaiBao" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản lý bài báo</title>
    <link rel="stylesheet" href="../css/QuanLy2.css?v=4" />
</head>
<body>
    <form id="form1" runat="server" method="post">
        <div class="background">
            <div class="header">
                <p><a href="login.aspx">🡠</a></p>
                <h2>QUẢN LÝ BÀI BÁO</h2>
            </div>

            <label>Tiêu đề</label>
            <textarea name="tieude" id="tieude" placeholder="enter title" runat="server"></textarea>
            <span id="errTitle" runat="server" class="error"></span>

            <label>Tóm tắt</label>
            <textarea name="tomtat" id="tomtat" placeholder="enter summary" runat="server"></textarea>
            <span id="errSummary" runat="server" class="error"></span>

            <label>Nội dung chính</label>
            <textarea name="noidung" id="noidung" placeholder="enter content" runat="server"></textarea>
            <span id="errContent" runat="server" class="error"></span>

            <div class="img-group">
                <label>Ảnh nổi bật</label>
                <input type="text" name="anhnoibat" id="anhnoibat" runat="server" />
                <img id="previewImg" runat="server" />
            </div>
            <span id="errImage" runat="server" class="error"></span>

            <label>Thể loại</label>
            <select name="theloai" id="theloai" runat="server">
                <option value="">[ CHỌN DANH MỤC ]</option>
                <option value="1">Việt Nam</option>
                <option value="2">Champions League</option>
                <option value="3">Tây Ban Nha</option>
                <option value="4">Đức</option>
                <option value="5">Pháp</option>
                <option value="6">Ý</option>
                <option value="7">Anh</option>
            </select>
            <span id="errCategory" runat="server" class="error"></span>

            <div class="button">
                <button class="btn" name="action" value="them">Thêm</button>
                <button class="btn" name="action" value="search">Tìm kiếm</button>
                <button class="btn" name="action" value="save">Xác nhận</button>
                <button class="btn" type="button" onclick="resetForm()">Nhập lại</button>
            </div>

            <h2>BÀI BÁO</h2>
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
    </form>
</body>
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

        if (!isValid) {
            e.preventDefault();
        }
    });

    function resetForm() {
        document.getElementById("form1").reset();

        document.getElementById("errTitle").innerText = "";
        document.getElementById("errSummary").innerText = "";
        document.getElementById("errContent").innerText = "";
        document.getElementById("errImage").innerText = "";
        document.getElementById("errCategory").innerText = "";
    }

    //pereview ảnh
    const inputImg = document.getElementById("anhnoibat");
    const preview = document.getElementById("previewImg");

    inputImg.addEventListener("input", function () {
        //lấy đường dẫn ảnh từ inputImg gán vào url
        let url = inputImg.value.trim();

        //nếu không chưa có link ảnh thì không hiện gì
        if (url === "") {
            preview.style.display = "none";
            preview.src = "";
            return;
        }

        //gán link ảnh = url
        preview.src = url;
        preview.style.display = "block";
    });

    // nếu ảnh lỗi
    preview.onerror = function () {
        preview.style.display = "none";
    };
</script>
</html>
