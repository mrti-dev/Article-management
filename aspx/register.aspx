<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="BTL.aspx.register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đăng ký</title>
    <link rel="stylesheet" href="../css/log_register.css?v=2" />
</head>
<body>
    <form id="form1" runat="server" method="post">
        <div class="background">
            <h2>ĐĂNG KÝ</h2>
            <label>Họ và tên</label>
            <input type="text" name="name" id="name" placeholder="Enter full name" runat="server">
            <span class="error" id="errName" runat="server"></span>

            <label>Tên đăng nhập</label>
            <input type="text" name="username" id="username" placeholder="Enter username" runat="server">
            <span class="error" id="errUsername" runat="server"></span>

            <label>Mật khẩu</label>
            <input type="password" name="password" id="password" placeholder="Enter password" runat="server">
            <span class="error" id="errPassword" runat="server"></span>

            <label>Số điện thoại</label>
            <input type="text" name="phonenumber" id="phonenumber" placeholder="Enter phone number" runat="server">
            <span class="error" id="errPhoneNumber" runat="server"></span>

            <label>Quê quán</label>
            <input type="text" name="QueQuan" id="QueQuan" placeholder="Enter que quan" runat="server">
            <span class="error" id="errQuequan" runat="server"></span>

            <div class="center">
                <button type="submit" class="btn btn_dangky">
                    ĐĂNG KÝ
                </button>
            </div>
            <div class="center">
                <p>Bạn đã có tài khoản?  <a href="login.aspx">Đăng nhập</a></p>
            </div>
        </div>
    </form>
</body>
<script>
    document.getElementById("form1").addEventListener("submit", function (e) {

        let isValid = true;

        let name = document.getElementById("name").value.trim();
        let username = document.getElementById("username").value.trim();
        let password = document.getElementById("password").value;
        let phone = document.getElementById("phonenumber").value.trim();

        let quequan = document.getElementById("QueQuan").value.trim();

        // clear lỗi
        document.getElementById("errName").innerText = "";
        document.getElementById("errUsername").innerText = "";
        document.getElementById("errPassword").innerText = "";
        document.getElementById("errPhoneNumber").innerText = "";

        document.getElementById("errQuequan").innerText = "";

        if (!/^[a-zA-ZÀ-ỹ\s]+$/.test(quequan)) {
            document.getElementById("errQuequan").innerText = "Chỉ chứa chữ.";
            isValid = false;
        }

        if (!/^[a-zA-ZÀ-ỹ\s]+$/.test(name)) {
            document.getElementById("errName").innerText = "Họ tên không hợp lệ.";
            isValid = false;
        }

        if (username.includes("admin")) {
            document.getElementById("errUsername").innerText = "Tài khoản không được chứa admin.";
            isValid = false;
        }
        else if (username.trim() === "") {
            document.getElementById("errUsername").innerText = "Không được để trống.";
            isValid = false;
        }
        else if (!/^[a-zA-Z0-9]+$/.test(username)) {
            document.getElementById("errUsername").innerText = "Tên DN không chứa ký tự đặc biệt.";
            isValid = false;
        }

        if (password.trim() === "") {
            document.getElementById("errPassword").innerText = "Không được để trống.";
            isValid = false;
        }
        else if (password.includes(" ")) {
            document.getElementById("errPassword").innerText = "Mật khẩu không được chứa khoảng trắng.";
            isValid = false;
        }

        if (phone.trim() === "") {
            document.getElementById("errPhoneNumber").innerText = "Không được để trống.";
            isValid = false;
        }
        else if (!/^(0[0-9]{9})$/.test(phone)) {
            document.getElementById("errPhoneNumber").innerText = "Chỉ chứa số, bắt đầu 0, tối đa 9 ký tự.";
            isValid = false;
        }

        if (!isValid) {
            e.preventDefault();
        }
    });
</script>
</html>
