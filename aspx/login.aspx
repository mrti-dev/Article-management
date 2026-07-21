<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="BTL.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../css/log_register.css?v=4">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
</head>
<body>
    <form id="form2" runat="server" method="post">
        <div class="background">
            <h2>ĐĂNG NHẬP</h2>
            <label>Tên đăng nhập</label>
            <input type="text" name="username" id="username" placeholder="Enter username" runat="server">
            <span class="error" id="errUsername" runat="server"></span>

            <label>Mật khẩu</label>
            <input type="password" name="password" id="password" placeholder="Enter password">

            <div class="buttonCheck">
                <input type="checkbox" name="checkSaveCockie" value="LuuDN" />Lưu thông tin đăng nhập
            </div>
            <br />

            <button type="submit" class="btn btn_dangnhap">
                ĐĂNG NHẬP
            </button>

            <a href="register.aspx" class="btn btn_dangky">ĐĂNG KÝ
            </a>
        </div>
    </form>
</body>
<script>
    document.getElementById("form2").addEventListener("submit", function (e) {
        let isValid = true;

        let username = document.getElementById("username").value.trim();
        let password = document.getElementById("password").value;

        document.getElementById("errUsername").innerHTML = "";

        if (username.trim() === "" || password.trim() === "") {
            document.getElementById("errUsername").innerHTML = "Tài khoản hoặc mật khẩu không đúng.";
            isValid = false;
        }

        if (!isValid) e.preventDefault();
    });
</script>
</html>
