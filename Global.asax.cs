using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace BTL
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Application["user"] = new List<user>();
            Application["article"] = new List<article>();

            List<article> baibao = new List<article>();

            baibao.Add(new article
            {
                mabaibao = 1,
                tieude = "Tuyển thủ Hà Lan gặp tai nạn kinh hoàng ở trận Liverpool vs Galatasaray giờ ra sao?",
                tomtat = "Tin vui cuối cùng cũng đã đến với Galatasaray khi Noa Lang, người vừa trải qua chấn thương kinh hoàng tại Liverpool, hiện đã khá hơn.",
                noidung = "Ngay sau khi rời sân trong đau đớn với chấn thương nghiêm trọng ở tay, Lang được đưa thẳng tới cơ sở y tế tại Liverpool để tiến hành phẫu thuật khẩn cấp. Theo thông báo từ đội bóng Thổ Nhĩ Kỳ, cầu thủ người Hà Lan bị “vết cắt nghiêm trọng ở ngón tay cái tay phải”, một dạng chấn thương không chỉ gây đau đớn mà còn tiềm ẩn nguy cơ ảnh hưởng dài hạn nếu không xử lý kịp thời.",
                anhnoibat = "../image/anhMaBao1.jpg",
                theloai = 2,
                ngaydang = new DateTime(2025, 7, 29),
            });

            baibao.Add(new article
            {
                mabaibao = 2,
                tieude = "Nhận định bóng đá Ninh Bình vs PVF-CAND, 18h00 ngày 21/3: Thắng để nuôi hy vọng!",
                tomtat = "Nhận định bóng đá trận Ninh Bình vs PVF-CAND diễn ra lúc 18h00ngày 10/3 trong khuôn khổ tứ kết Cúp Quốc gia – Chứng khoán LPBank 2025/26. Bongdaplus phân tích thông tin lực lượng, đội hình dự kiến, dự đoán tỉ số.",
                noidung = "Ninh Bình đang có 5 trận liền chưa biết thắng ở đấu trường V.League, điều này đã tạo ra sự căng thẳng lớn trong chính nội bộ đội bóng. Nói thế bởi, ngay cả HLV tạm quyền Vũ Tiến Thành đã lên tiếng chê bai cầu thủ và người tiền nhiệm sau những trận đấu không như ý vừa qua, khiến không khí đội bóng căng như dây đàn. Vì vậy ở trận tứ kết Cúp QG, mục tiêu của Ninh Bình là phải thắng để có mặt ở bán kết. Đồng thời, trận thắng ấy cũng giúp họ tự tin hơn khi quay lại đấu trường V.League.",
                anhnoibat = "../image/anhMaBao2.jpg",
                theloai = 1,
                ngaydang = new DateTime(2025, 8, 19),
            });

            baibao.Add(new article
            {
                mabaibao = 3,
                tieude = "Xuân Son lại khiến HLV Kim Sang Sik lo lắng",
                tomtat = "Xuân Son phải tập riêng cùng bác sỹ trong buổi tập thứ 2 của ĐT Việt Nam.",
                noidung = "Tiền đạo Xuân Son đã bước vào tập luyện cùng ĐT Việt Nam để chuẩn bị cho trận giao hữu gặp Bangladesh và Malaysia ở vòng loại Asian Cup 2027. Dù vậy ngay trong buổi tập đầu tiên, tiền đạo nhập tịch này đã khiến HLV Kim Sang Sik không khỏi lo lắng. Xuân Son không thể hoàn thành trọn vẹn buổi tập, sớm phải rời sân ra nghỉ vì gặp vấn đề cơ đùi trái. Xuân Son tỏ ra khá đau, sau đó phải chườm đá bên ngoài sân. Ban huấn luyện lập tức cho anh rời buổi tập sớm nhằm tránh rủi ro nặng hơn. Dù vậy, theo nguồn tin của Bongdaplus, chân sút gốc Brazil không gặp vấn đề chấn thương nghiêm trọng. Anh sẽ được đội ngũ bác sỹ theo dõi sát sao về thể trạng hiện tại. \n" +
                "Ở buổi tập thứ 2 của ĐT Việt Nam diễn ra chiều ngày 22/3, Xuân Son tiếp tục không xỏ giày vào sân. Sau phần khởi động cùng các đồng đội, tiền đạo nhập tịch ở ngoài tập riêng với bác sỹ Trần Huy Thọ. Xuân Son cần nghỉ ngơi ít ngày để có thể lấy lại được thể trạng tốt nhất. Khi toàn đội hội quân đầy đủ, Xuân Son được kỳ vọng sẽ tham gia vào quá trình xây dựng lối chơi, hướng tới mục tiêu giành chiến thắng trước Malaysia.",
                anhnoibat = "../image/anhMaBao3.jpg",
                theloai = 1,
                ngaydang = new DateTime(2025, 9, 19),
            });

            baibao.Add(new article
            {
                mabaibao = 4,
                tieude = "Raphinha đóng sập cánh cửa đá chính trước mắt Rashford",
                tomtat = "Trận đại thắng trước Newcastle không chỉ giúp Barca giành tấm vé đi tiếp vào tứ kết Champions League, mà còn là lời khẳng định về trình tự ưu tiên của HLV Hansi Flick. Trong khi Raphinha bùng nổ với danh hiệu MVP, Marcus Rashford lại tiếp tục lẳng lặng tiến vào đường hầm.",
                noidung = "Chỉ cách đây vài tuần, Rashford vẫn còn đứng trước một viễn cảnh tươi sáng tại Camp Nou. Trong bối cảnh Raphinha vừa chấn thương vừa sa sút phong độ, tiền đạo người Anh đã được trao cơ hội vàng. Với tốc độ và khả năng dứt điểm đa dạng, cầu thủ thuộc biên chế MU tưởng chừng đã có thể đóng đinh suất đá chính bên hành lang cánh trái của đội bóng xứ Catalunya.",
                anhnoibat = "../image/anhMaBao4.jpg",
                theloai = 3,
                ngaydang = new DateTime(2025, 10, 12),
            });

            baibao.Add(new article
            {
                mabaibao = 5,
                tieude = "Harry Kane và cuộc săn kỷ lục của Robert Lewandowski",
                tomtat = "Không chỉ là đầu tàu trên hàng công của Bayern Munich, Harry Kane còn đang bước vào một cuộc đua mang tính biểu tượng: chinh phạt kỷ lục 41 bàn/mùa tại Bundesliga do Robert Lewandowski thiết lập ở mùa 2020/21.",
                noidung = "Sau 31 pha lập công, Kane vẫn còn kém 10 bàn so với cột mốc lịch sử của Lewy. Nhìn qua, đây là khoảng cách lớn, đặc biệt khi mùa giải chỉ còn 7 vòng. Nhưng với một tiền đạo đang duy trì hiệu suất ổn định như Kane, vấn đề không nằm ở con số tuyệt đối, mà ở khả năng bùng nổ trong từng giai đoạn ngắn.\r\n\r\nChính Kane cũng không né tránh thực tế này. Anh thừa nhận con đường phía trước không đơn giản, nhưng mọi thứ vẫn nằm trong tầm kiểm soát: “Chỉ cần một cú hat-trick hoặc vài trận lập cú đúp liên tiếp, mọi thứ sẽ trở nên khả thi hơn rất nhiều”.",
                anhnoibat = "../image/anhMaBao5.jpg",
                theloai = 4,
                ngaydang = new DateTime(2025, 11, 9),
            });

            baibao.Add(new article
            {
                mabaibao = 6,
                tieude = "Maguire chỉ là 'con ghẻ' của Tuchel",
                tomtat = "HLV Thomas Tuchel thừa nhận Harry Maguire đang xếp sau 4 trung vệ trong cuộc cạnh tranh suất dự World Cup 2026 của tuyển Anh, bất chấp phong độ ấn tượng gần đây.",
                noidung = "Cụ thể, Tuchel đánh giá cao bộ đôi của Man City là John Stones và Marc Guehi, bên cạnh Ezri Konsa của Aston Villa và Trevoh Chalobah của Chelsea.\r\n\r\nChia sẻ về Maguire, Tuchel nói: \"Cậu ấy chơi đúng như những gì tôi kỳ vọng, một trung vệ chắc chắn, xử lý bóng tốt, bình tĩnh, mạnh trong không chiến và rất nguy hiểm ở các tình huống cố định. Tôi chưa thay đổi quan điểm. Tôi thấy có những cầu thủ khác phù hợp hơn để đá chính, với hồ sơ khác biệt\".\r\n\r\nDù vậy, Tuchel vẫn đánh giá cao vai trò của Maguire trong các trận đấu knock-out: \"Cậu ấy có thể rất quan trọng, đặc biệt khi cần bảo vệ tỷ số hoặc tận dụng bóng bổng, ném biên dài và các tình huống cố định\".",
                anhnoibat = "../image/anhMaBao6.jpg",
                theloai = 7,
                ngaydang = new DateTime(2025, 12, 1),
            });

            baibao.Add(new article
            {
                mabaibao = 7,
                tieude = "Cole Palmer chán nản tại Chelsea, sẵn sàng gia nhập MU",
                tomtat = "Cole Palmer được cho là đang ngày càng thất vọng với cuộc sống tại Chelsea và có thể cân nhắc rời CLB ngay trong mùa hè tới, trong bối cảnh nhiều ông lớn châu Âu đang theo sát tình hình của anh.",
                noidung = "Nguyên nhân chính khiến Palmer không hài lòng được cho là xuất phát từ sự thay đổi chiến thuật của Chelsea. Cầu thủ 23 tuổi cảm thấy hệ thống hiện tại không còn mang lại khoảng trống để anh phát huy tối đa khả năng sáng tạo trên sân. Điều này ảnh hưởng rõ rệt đến phong độ của anh so với mùa giải trước.\r\n\r\nBên cạnh đó, Palmer cũng nhớ sự ăn ý với tiền đạo Nicolas Jackson, người hiện đang khoác áo Bayern Munich theo dạng cho mượn cả mùa. Tốc độ và khả năng di chuyển của Jackson từng bổ trợ rất tốt cho lối chơi của Palmer, giúp anh bùng nổ với 18 bàn thắng và 14 kiến tạo ở mùa giải trước.\r\n\r\nJackson rời Chelsea vào tháng 9 sau khi đội bóng chiêu mộ thêm các tiền đạo Joao Pedro và Liam Delap. Sự thay đổi nhân sự này khiến hàng công Chelsea thiếu đi sự kết nối quen thuộc, góp phần khiến Palmer gặp khó khăn.",
                anhnoibat = "../image/anhMaBao7.jpg",
                theloai = 7,
                ngaydang = new DateTime(2026, 2, 28),
            });

            baibao.Add(new article
            {
                mabaibao = 8,
                tieude = "Enrique mong muốn PSG tái hiện ‘ký ức đẹp’ trước Liverpool",
                tomtat = "Luis Enrique không né tránh quá khứ khi nói về cuộc đối đầu giữa PSG và Liverpool tại tứ kết Champions League. Ngược lại, ông nhấn mạnh rằng đội nhà muốn tái hiện “một ký ức đẹp” khi đối đầu với The Kop.",
                noidung = "Nhà cầm quân người Tây Ban Nha nhắc lại giai đoạn trước đó khi Liverpool được xem là đội mạnh nhất châu Âu, chơi thứ bóng đá ở đẳng cấp rất cao. Việc The Kop có vấn đề ở giải quốc nội mùa này không làm thay đổi đánh giá đó. Với Enrique, những trận đấu kiểu này không tồn tại khái niệm “đội bóng chiếu trên”.\r\n\r\nThông điệp của Lucho đơn giản là, ông tin vào đội hình PSG, những cầu thủ “thông minh” và hiểu rõ yêu cầu của các trận đấu lớn. Hai lượt trận, một ở Paris, một tại Anfield, sẽ là bài kiểm tra thực sự.\r\n\r\nSong song với đó là câu chuyện quen thuộc về lịch thi đấu. Enrique thừa nhận PSG muốn có điều kiện tốt nhất trước trận gặp Liverpool, bao gồm khả năng điều chỉnh lịch ở Ligue 1, nhưng ông cũng không gây áp lực. Bởi theo ông, mỗi đội đều có lợi ích riêng.\r\n\r\nPSG sẽ trở lại sau loạt trận quốc tế bằng cuộc tiếp đón Toulouse, trước khi bước vào trận tứ kết lượt đi. Trong khi đó, Liverpool còn phải đối đầu Man City ở giải đấu quốc nội.\r\n\r\nKý ức đẹp là một phần. Nhưng với Lucho, điều quan trọng hơn là PSG tái hiện được đẳng cấp ở hiện tại.",
                anhnoibat = "../image/anhMaBao8.jpg",
                theloai = 2,
                ngaydang = new DateTime(2026, 3, 30),
            });

            baibao.Add(new article
            {
                mabaibao = 9,
                tieude = "Neuer và Bayern Munich hoãn gia hạn hợp đồng vì chấn thương",
                tomtat = "Quyết định tạm hoãn đàm phán gia hạn giữa Manuel Neuer và Bayern Munich không gây bất ngờ, nhưng lại phản ánh rõ thực tế rằng, ngay cả một biểu tượng cũng không thể đứng ngoài quy luật của thời gian và thể trạng.",
                noidung = "Ở tuổi 40, Neuer không còn ở vị thế có thể “ký rồi tính sau”. Một chấn thương rách cơ tưởng chừng không quá nghiêm trọng, nhưng lại đến đúng thời điểm nhạy cảm, khiến thủ thành người Đức buộc phải chậm lại, quan sát quá trình hồi phục.\r\n\r\nTheo cách tiếp cận hiện tại, việc đánh giá lại cơ thể trước khi đưa ra quyết định với Neuer là hợp lý. Không còn là câu chuyện của danh tiếng hay di sản, mà là bài toán về khả năng duy trì cường độ ở đỉnh cao của thủ thành 40 tuổi này.\r\n\r\nPhía Hùm xám xứ Bavaria cũng chọn cách tiếp cận “linh hoạt”. Bayern không ra tối hậu thư, không gây áp lực thời gian. GĐTT Christoph Freund nói thẳng rằng, điều quan trọng là cảm nhận của Neuer sau khi trở lại thi đấu, đặc biệt trong giai đoạn tháng 4 và tháng 5 sắp tới. Đây là quãng thời gian đủ dài để kiểm chứng xem một cơ thể đã chịu nhiều tổn thương còn đáp ứng được bóng đá đỉnh cao hay không. Cần nhấn mạnh rằng, Neuer từng có ý định giải nghệ khi chấn thương đeo bám.\r\n\r\nHLV Vincent Kompany vẫn bảo vệ đội trưởng của mình. Những gì Neuer thể hiện mùa này  (ra sân 29 trận, để thủng lưới 27 bàn, 10 lần giữ sạch lưới) là bằng chứng cho thấy đẳng cấp của anh chưa biến mất. Nhưng nhà cầm quan người Bỉ cũng không né tránh thực tế. Với Neuer, duy trì phong độ ở tuổi này là vấn đề của ý chí và kỷ luật, chứ không đơn thuần là chuyên môn. Nói cách khác, Neuer vẫn giỏi, nhưng cái giá để duy trì điều đó ngày càng lớn.\r\n\r\nMốc thời gian được nhắc đến ở đây chính là sau trận tứ kết lượt về Champions League với Real Madrid, mang ý nghĩa rõ ràng. Đó không chỉ là một cột mốc thể lực, mà còn là thước đo năng lực trong môi trường áp lực cao. Nếu Neuer vượt qua được giai đoạn này với trạng thái ổn định, cánh cửa gia hạn sẽ mở ra. Ngược lại, Bayern buộc phải tính toán đến những phương án khác.\r\n\r\nThực tế, CLB xứ Bavaria đã bắt đầu chuẩn bị cho tương lai không Neuer. Jonas Urbig được xác định là phương án dài hạn, trong khi những cái tên như Alexander Nubel hay Daniel Peretz nhiều khả năng không còn nằm trong kế hoạch. Việc giữ Neuer thêm một mùa, nếu xảy ra, sẽ mang ý nghĩa chuyển giao nhiều hơn là tiếp tục xây dựng xung quanh anh.\r\n\r\nQuan điểm từ bên ngoài cũng không khác biệt. Cựu HLV thủ môn của ĐT Đức, Andreas Kopke, tin rằng Neuer có thể ở lại thêm một năm, chủ yếu để dẫn dắt thế hệ kế cận của Bayern. Nhưng ngay cả trong kịch bản này, vai trò của anh cũng sẽ thay đổi,từ trụ cột không thể thay thế thành điểm tựa kinh nghiệm.",
                anhnoibat = "../image/anhMaBao9.jpg",
                theloai = 4,
                ngaydang = new DateTime(2026, 3, 30),
            });

            baibao.Add(new article
            {
                mabaibao = 10,
                tieude = "Kylian Mbappe nói dối không biết ngượng miệng",
                tomtat = "Kylian Mbappe đã liên tục nói dối, để giữ hình ảnh cho Real Madrid. Qua đó, anh tự làm vấy bẩn hình ảnh của bản thân.",
                noidung = "Chấn thương gối trái mà tiền đạo Kylian Mbappe gặp phải hồi cuối năm ngoái, sau trận thua 0-2 trên sân nhà Bernabeu trước Celta Vigo tại vòng 15 La Liga, lẽ ra phải được xử lý một cách chuẩn xác và cẩn trọng. Nhưng vì sự vô trách nhiệm đến ấu trĩ của nhiều bộ phận liên quan, tình trạng của tuyển thủ Pháp trở nên nghiêm trọng hơn. Gần đây, anh liên tục phải nghỉ thi đấu. Kết quả chụp MRI cho thấy, dây chằng gối trái của Mbappe có vết rách nhỏ.\r\n\r\nBi kịch này đã xảy đến với Kylian Mbappe từ một sai lầm không thể tha thứ của bộ phận y tế. Theo nhà báo Daniele Riolo của RMC Sport, chân sút số 1 của Real Madrid dính chấn thương gối trái. Nhưng bác sĩ khám lại chụp nhầm… gối phải. Vì thế, phác đồ điều trị cho tuyển thủ Pháp được xây dựng sai ngay từ đầu. Chấn thương trở nên kéo dài và tiềm ẩn rủi ro rất lớn đối với Mbappe, đặc biệt trong bối cảnh VCK World Cup 2026 chỉ còn 3 tháng nữa khởi tranh. \r\n\r\nĐáng nói là cách xử lý của Real Madrid. Thay vì thẳng thắn nhìn nhận sai lầm họ lại muốn ém nhẹm câu chuyện bi hài tưởng chừng chỉ xuất hiện ở thời kỳ mông muội xa xưa của loài người. Lãnh đạo CLB yêu cầu Kylian Mbappe tuyệt đối giữ im lặng, không chia sẻ bất kỳ thông tin gì liên quan đến chấn thương của anh. Họ sợ câu chuyện ngớ ngẩn đó gây ảnh hưởng nghiêm trọng đến uy tín của Real Madrid. \r\n\r\nKhi câu chuyện dần hé lộ, Real Madrid tiếp tục đề nghị Mbappe “té nước theo mưa”, bằng cách nói dối rằng chấn thương gối phải đã được chữa lành và chấn thương gối trái là mới vừa dính phải.\r\nĐó là lý do mới đây, Kylian Mbappe đã xuất hiện trước truyền thông, luôn miệng phủ nhận thông tin từ RMC Sport. Chân sút 27 tuổi này khẳng định chắc như đinh đóng cột rằng, bộ phận y tế của Real Madrid và các bác sĩ làm việc không mắc sai sót như tin đồn. Bên cạnh đó, Mbappe kêu gọi nhà báo Daniele Riolo phải có lời xin lỗi. Tuy nhiên, “giấy không gói được lửa”, những động thái và hành động trong thời gian vừa qua của Real Madrid và Mbappe đã tự tố cáo họ.\r\n\r\nMbappe liên tục nhấn mạnh rằng, bác sĩ và bộ phận y tế của Real Madrid không hề mắc sai lầm, rằng họ đã làm đúng trách nhiệm. Nhưng sau đó, anh lại từ chối tiếp nhận điều trị từ bộ phận y tế tại Bernabeu. Thay vào đó, anh đáp máy bay về Pháp để nhờ một bác sĩ có uy tín tại Lyon lên phác đồ điều trị để giải quyết dứt điểm chấn thương gối trái. Điều đó cho thấy rằng, tiền đạo 27 tuổi này đã không còn niềm tin vào những chuyên gia y tế của Real Madrid.",
                anhnoibat = "../image/anhMaBao10.jpg",
                theloai = 3,
                ngaydang = new DateTime(2026, 3, 30),
            });

            Application["article"] = baibao;

            List<user> u = new List<user>();
            u.Add(new user
            {
                ten = "Vũ Mạnh Tiến",
                taikhoan = "user",
                matkhau = "123456",
                sdt = "0989132003",
            });
            Application["user"] = u;
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}