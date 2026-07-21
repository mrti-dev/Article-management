<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyTaiKhoan.aspx.cs" Inherits="BTL.aspx.QuanLyTaiKhoan" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản lý</title>
    <link rel="stylesheet" href="../css/QuanLy.css?v=2" />
</head>
<body>
    <form id="form1" runat="server" method="post">
        <div class="background">
            <div class="header">
                <p><a href="login.aspx">🡠</a></p>
                <h2>Quản lý tài khoản</h2>
            </div>

            <label>Họ và tên</label>
            <input type="text" name="name" id="name" placeholder="Enter full name" runat="server" />
            <span class="error" id="errName" runat="server"></span>

            <label>Tài khoản</label>
            <input
                type="text"
                name="username"
                id="username"
                placeholder="Enter full username" runat="server" />
            <span class="error" id="errUserName" runat="server"></span>

            <label>Mật khẩu</label>
            <input
                name="password"
                id="password"
                placeholder="Enter full password" runat="server" />
            <span class="error" id="errPassword" runat="server"></span>

            <label>SDT</label>
            <input
                type="text"
                name="phone"
                id="phone"
                placeholder="Enter full phone number" runat="server" />
            <span class="error" id="errPhone" runat="server"></span>

            <div class="button">
                <button type="submit" class="btn" name="action" value="save">Xác nhận</button>
                <button type="submit" class="btn" name="action" value="search">Tìm kiếm</button>
            </div>
            <h2>Tài khoản</h2>
            <table>
                <thead>
                    <tr>
                        <th>STT</th>
                        <th>Họ Tên</th>
                        <th>Tài khoản</th>
                        <th>Mật khẩu</th>
                        <th>SDT</th>
                        <th>Quê quán</th>
                        <th>Sửa</th>
                        <th>Xóa TK</th>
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

        let ten = document.getElementById("name").value.trim();
        let matkh = document.getElementById("password").value;
        let sdt = document.getElementById("phone").value.trim();

        document.getElementById("errName").innerText = "";
        document.getElementById("errPassword").innerText = "";
        document.getElementById("phone").innerText = "";

        // điều kiện
        let regexName = /^[a-zA-ZÀ-ỹ\s]+$/;
        let regexPhone = /^[0-9]+$/;

        if (!regexName.test(ten)) {
            document.getElementById("errName").innerText = "Họ tên chỉ được chứa chữ cái.";
            isValid = false;
        }

        if (matkh.trim() === "") {
            document.getElementById("errPassword").innerText = "Mật khẩu không được để trống.";
            isValid = false;
        }
        else if (matkh.includes(" ")) {
            document.getElementById("errPassword").innerText = "Mật khẩu không được chứa khoảng trắng.";
            isValid = false;
        }

        if (!regexPhone.test(sdt)) {
            document.getElementById("errPhone").innerText = "SĐT chỉ được chứa số.";
            isValid = false;
        }

        if (!isValid) {
            e.preventDefault();
        }
    });
</script>
</html>
