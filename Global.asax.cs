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

            baibao.Add(new article
            {
                mabaibao = 11,
                tieude = "ĐT Việt Nam chốt danh sách 23 cầu thủ dự vòng loại Asian Cup 2027",
                tomtat = "HLV Kim Sang Sik chính thức công bố danh sách 23 cầu thủ ĐT Việt Nam tham dự vòng loại Asian Cup 2027 với nhiều bất ngờ.",
                noidung = "HLV Kim Sang Sik đã điền tên 23 cầu thủ vào danh sách chính thức tham dự vòng loại Asian Cup 2027. So với đợt tập trung trước, nhà cầm quân người Hàn Quốc có những sự điều chỉnh nhân sự đáng chú ý nhằm hướng đến mục tiêu giành vé dự VCK.\r\n\r\nĐáng chú ý, tiền đạo nhập tịch Xuân Son vẫn có tên trong danh sách bất chấp vấn đề thể lực. Bên cạnh đó, một số gương mặt trẻ như Nguyễn Thái Sơn, Nguyễn Văn Trường cũng được trao cơ hội. Ở hàng thủ, bộ đôi trung vệ Nguyễn Thanh Bình và Bùi Tiến Dũng tiếp tục đóng vai trò chủ chốt.\r\n\r\nĐT Việt Nam sẽ có hai trận đấu quan trọng gặp Malaysia và Bangladesh. Mục tiêu của thầy trò HLV Kim Sang Sik là giành trọn 6 điểm để nuôi hy vọng cạnh tranh vé dự VCK Asian Cup 2027.",
                anhnoibat = "../image/anhMaBao1.jpg",
                theloai = 1,
                ngaydang = new DateTime(2026, 4, 1),
            });

            baibao.Add(new article
            {
                mabaibao = 12,
                tieude = "Real Madrid trình làng 'siêu máy tính' mới giữa lúc khủng hoảng chấn thương",
                tomtat = "Real Madrid đã chính thức ra mắt tiền vệ tân binh trong kỳ chuyển nhượng mùa đông, được kỳ vọng sẽ giải bài toán tuyến giữa đầy biến động.",
                noidung = "Real Madrid vừa có sự bổ sung quan trọng ở khu vực trung tuyến khi chính thức ký hợp đồng với tiền vệ trẻ người Pháp, người được ví như 'siêu máy tính' nhờ khả năng đọc trận đấu siêu hạng. Bản hợp đồng có thời hạn 5 năm với mức phí chuyển nhượng lên tới 80 triệu euro.\r\n\r\nSự xuất hiện của tân binh này đến trong bối cảnh Real Madrid đang khủng hoảng chấn thương nghiêm trọng ở hàng tiền vệ. Chủ tịch Florentino Perez hy vọng tân binh sẽ nhanh chóng hòa nhập và trở thành trụ cột trong phần còn lại của mùa giải.\r\n\r\nHLV Ancelotti tỏ ra hài lòng với sự bổ sung này: 'Cậu ấy là một trong những tài năng trẻ xuất sắc nhất châu Âu, sở hữu kỹ thuật cá nhân điêu luyện và nhãn quan chiến thuật tuyệt vời. Tôi tin cậu ấy sẽ tỏa sáng tại Bernabeu'.",
                anhnoibat = "../image/anhMaBao2.jpg",
                theloai = 3,
                ngaydang = new DateTime(2026, 4, 2),
            });

            baibao.Add(new article
            {
                mabaibao = 13,
                tieude = "Bayern Munich tính 'cướp' mục tiêu 100 triệu euro của Arsenal",
                tomtat = "HĐQT Bayern Munich đã lên kế hoạch chiêu mộ ngôi sao tấn công đang được Arsenal theo đuổi sát sao, với mức giá có thể lên tới 100 triệu euro.",
                noidung = "Theo thông tin từ tờ Bild, Bayern Munich đang chuẩn bị bước vào cuộc đua giành chữ ký của tiền đạo cánh người Bồ Đào Nha, người cũng đang nằm trong tầm ngắm của Arsenal. Hùm xám xứ Bavaria sẵn sàng chi ra 100 triệu euro để có được sự phục vụ của cầu thủ này.\r\n\r\nHLV Vincent Kompany xem đây là ưu tiên hàng đầu trong kỳ chuyển nhượng mùa hè nhằm tăng cường sức mạnh cho hàng công. Bayern muốn có sự bổ sung chất lượng bên cạnh Harry Kane để duy trì sức cạnh tranh ở cả Bundesliga và Champions League.\r\n\r\nTuy nhiên, Arsenal cũng không dễ dàng bỏ cuộc. HLV Arteta đã xác định cầu thủ này là mục tiêu số một và sẵn sàng đáp ứng mọi yêu cầu từ phía CLB chủ quản.",
                anhnoibat = "../image/anhMaBao3.jpg",
                theloai = 4,
                ngaydang = new DateTime(2026, 4, 3),
            });

            baibao.Add(new article
            {
                mabaibao = 14,
                tieude = "Paris Saint-Germain hủy diệt Marseille 5-1 trong trận Le Classique",
                tomtat = "PSG đã có chiến thắng hủy diệt trước đại kình địch Marseille ngay trên sân khách, qua đó củng cố vững chắc ngôi đầu bảng Ligue 1.",
                noidung = "Paris Saint-Germain đã trình diễn một trong những màn trình diễn hay nhất mùa giải khi đè bẹp Marseille với tỷ số 5-1 ngay tại sân Velodrome. Bộ ba tấn công của PSG đã có một ngày thi đấu thăng hoa với những pha phối hợp đẹp mắt.\r\n\r\nNgay phút thứ 8, Ousmane Dembele đã mở tỷ số cho đội khách sau một pha solo tốc độ bên cánh phải. Đến phút 25, Bradley Barcola nhân đôi cách biệt. Hiệp một kết thúc với tỷ số 3-0 sau cú đánh đầu của trung vệ Marquinhos.\r\n\r\nSang hiệp hai, PSG tiếp tục duy trì sức ép. Randal Kolo Muani nâng tỷ số lên 4-0 trước khi Marseille có bàn danh dự. Goncalo Ramos ấn định chiến thắng 5-1 ở phút cuối trận. Chiến thắng này giúp PSG nới rộng khoảng cách lên thành 12 điểm so với đội nhì bảng.",
                anhnoibat = "../image/anhMaBao4.jpg",
                theloai = 5,
                ngaydang = new DateTime(2026, 4, 5),
            });

            baibao.Add(new article
            {
                mabaibao = 15,
                tieude = "Juventus trở lại đường đua Scudetto sau chiến thắng nghẹt thở trước Inter",
                tomtat = "Juventus đã đánh bại Inter Milan với tỷ số 3-2 trong trận Derby d'Italia kịch tính, qua đó thu hẹp khoảng cách với ngôi đầu Serie A.",
                noidung = "Trận Derby d'Italia giữa Juventus và Inter Milan đã diễn ra vô cùng kịch tính và hấp dẫn. Ngay phút thứ 5, Dusan Vlahovic đã đưa Juventus vươn lên dẫn trước bằng một cú volley đẹp mắt. Inter Milan nhanh chóng đáp trả với bàn gỡ hòa của Lautaro Martinez ở phút 18.\r\n\r\nHiệp hai chứng kiến sự bùng nổ của cả hai đội. Federico Chiesa tái lập thế dẫn bàn cho Juventus ở phút 52, nhưng Inter một lần nữa gỡ hòa nhờ công của Hakan Calhanoglu từ chấm phạt đền ở phút 68.\r\n\r\nKhi trận đấu tưởng chừng sẽ kết thúc với tỷ số hòa, thì đến phút 88, tiền vệ trẻ Nicolo Fagioli đã tỏa sáng với cú sút xa ngoạn mục ấn định chiến thắng 3-2 cho Juventus. Chiến thắng này giúp Bà đầm già thành Turin thu hẹp khoảng cách với Inter trên bảng xếp hạng xuống còn 3 điểm.",
                anhnoibat = "../image/anhMaBao5.jpg",
                theloai = 6,
                ngaydang = new DateTime(2026, 4, 6),
            });

            baibao.Add(new article
            {
                mabaibao = 16,
                tieude = "HLV Ten Hag bị sa thải sau chuỗi trận thất vọng của MU",
                tomtat = "Ban lãnh đạo Manchester United đã chính thức sa thải HLV Erik ten Hag sau chuỗi 7 trận không thắng tại Premier League.",
                noidung = "Manchester United đã chính thức chấm dứt hợp đồng với HLV Erik ten Hag sau chuỗi thành tích bết bát tại Premier League. Quyết định được đưa ra sau trận thua 0-3 trước Aston Villa, trận thua thứ 5 trong 7 trận gần nhất của Quỷ đỏ.\r\n\r\nNgười hâm mộ MU đã nhiều lần bày tỏ sự bất bình với lối chơi thiếu thuyết phục của đội bóng dưới thời Ten Hag. Dù đã được đầu tư mạnh mẽ trên thị trường chuyển nhượng, nhưng Manchester United vẫn thi đấu bạc nhược và hiện đang đứng ở vị trí thứ 12 trên bảng xếp hạng.\r\n\r\nCác ứng cử viên thay thế Ten Hag đã được liệt kê, bao gồm HLV Thomas Tuchel, HLV Roberto De Zerbi của Brighton và HLV Zinedine Zidane. Ban lãnh đạo MU dự kiến sẽ bổ nhiệm HLV mới trong vòng 48 giờ tới.\r\n\r\nCựu danh thủ Gary Neville nhận xét: 'MU cần một cuộc cách mạng thực sự, không chỉ thay HLV mà còn phải thay đổi tư duy từ trên xuống dưới'. Bài toán lớn nhất của MU lúc này là tìm ra người có đủ tầm vóc để đưa CLB trở lại đỉnh cao.",
                anhnoibat = "../image/anhMaBao6.jpg",
                theloai = 7,
                ngaydang = new DateTime(2026, 4, 7),
            });

            baibao.Add(new article
            {
                mabaibao = 17,
                tieude = "Việt Nam thắng Malaysia 2-0, mở toang cánh cửa dự Asian Cup",
                tomtat = "ĐT Việt Nam đã có chiến thắng quan trọng 2-0 trước Malaysia nhờ các pha lập công của Tiến Linh và Hoàng Đức.",
                noidung = "ĐT Việt Nam đã bước một chân vào VCK Asian Cup 2027 sau chiến thắng thuyết phục 2-0 trước Malaysia trên sân Mỹ Đình. Ngay từ những phút đầu tiên, các học trò của HLV Kim Sang Sik đã tràn lên tấn công và sớm có bàn mở tỷ số ở phút 12.\r\n\r\nNguyễn Tiến Linh đã có pha đánh đầu hiểm hóc từ quả tạt của Vũ Văn Thanh, làm tung lưới thủ môn Malaysia. Bàn thắng giúp tinh thần ĐT Việt Nam lên cao và liên tục tạo ra sức ép về phía khung thành đối phương.\r\n\r\nSang hiệp hai, Nguyễn Hoàng Đức nhân đôi cách biệt với một cú sút xa đẹp mắt từ ngoài vòng cấm ở phút 56. Chiến thắng này giúp ĐT Việt Nam vươn lên dẫn đầu bảng và gần như chắc suất tham dự VCK Asian Cup 2027. HLV Kim Sang Sik dành lời khen ngợi cho tinh thần thi đấu của các học trò.",
                anhnoibat = "../image/anhMaBao7.jpg",
                theloai = 1,
                ngaydang = new DateTime(2026, 4, 8),
            });

            baibao.Add(new article
            {
                mabaibao = 18,
                tieude = "Champions League: Barcelona ngược dòng ngoạn mục trước Dortmund",
                tomtat = "Barcelona đã có màn lội ngược dòng không tưởng trước Dortmund tại tứ kết Champions League, thắng 4-2 sau khi bị dẫn trước 2 bàn.",
                noidung = "Sân Camp Nou đã chứng kiến một trong những màn ngược dòng ấn tượng nhất trong lịch sử Champions League. Dortmund đã có hiệp một hoàn hảo khi dẫn trước Barcelona 2-0 nhờ các pha lập công của Adeyemi và Brandt.\r\n\r\nTuy nhiên, bước ngoặt trận đấu xảy ra ở đầu hiệp hai khi HLV Hansi Flick có những điều chỉnh chiến thuật hợp lý. Raphinha rút ngắn tỷ số xuống còn 1-2 ở phút 52, trước khi Lamine Yamal gỡ hòa 2-2 ở phút 67.\r\n\r\nCú đúp của Robert Lewandowski trong 10 phút cuối trận đã hoàn tất màn lội ngược dòng ngoạn mục cho Barcelona. Chiến thắng 4-2 giúp Barca chiếm lợi thế lớn trước trận lượt về tại Đức. HLV Flick không giấu nổi niềm tự hào: 'Đây là tinh thần Barcelona mà tôi muốn thấy'.",
                anhnoibat = "../image/anhMaBao8.jpg",
                theloai = 2,
                ngaydang = new DateTime(2026, 4, 9),
            });

            baibao.Add(new article
            {
                mabaibao = 19,
                tieude = "Lyon gây sốc với chiến thắng 4-0 trước PSG tại Ligue 1",
                tomtat = "Olympique Lyon đã tạo nên cơn địa chấn tại Ligue 1 khi đè bẹp đội đầu bảng PSG với tỷ số 4-0 ngay trên sân nhà Groupama.",
                noidung = "Olympique Lyon đã có một trong những chiến thắng vĩ đại nhất lịch sử CLB khi hủy diệt PSG với tỷ số 4-0. Alexandre Lacazette mở tỷ số cho Lyon ngay phút thứ 3 sau một pha phối hợp đẹp mắt. Rayan Cherki nhân đôi cách biệt ở phút 25 với một pha solo xuất thần.\r\n\r\nSang hiệp hai, Lyon tiếp tục duy trì sức ép. Corentin Tolisso ghi bàn thứ ba ở phút 58 trước khi Lacazette hoàn tất cú đúp ở phút 72, ấn định chiến thắng 4-0. Đây là trận thua đậm nhất của PSG dưới thời HLV Luis Enrique.\r\n\r\nChiến thắng này giúp Lyon vươn lên vị trí thứ 3 trên bảng xếp hạng, trong khi PSG dù thua vẫn đứng đầu. Tuy nhiên, khoảng cách đã bị thu hẹp xuống còn 7 điểm, khiến cuộc đua vô địch Ligue 1 trở nên hấp dẫn hơn bao giờ hết.",
                anhnoibat = "../image/anhMaBao9.jpg",
                theloai = 5,
                ngaydang = new DateTime(2026, 4, 10),
            });

            baibao.Add(new article
            {
                mabaibao = 20,
                tieude = "AC Milan chiêu mộ thành công 'người thừa' của Chelsea với giá 0 đồng",
                tomtat = "AC Milan đã hoàn tất thương vụ chiêu mộ tiền vệ người Anh dưới dạng chuyển nhượng tự do sau khi anh bị Chelsea thanh lý hợp đồng.",
                noidung = "AC Milan vừa có một phi vụ cực kỳ thông minh trên thị trường chuyển nhượng khi chiêu mộ thành công tiền vệ người Anh dưới dạng chuyển nhượng tự do. Cầu thủ này đã bị Chelsea thanh lý hợp đồng sớm do không nằm trong kế hoạch của HLV mới.\r\n\r\nTiền vệ 27 tuổi ký hợp đồng 3 năm với Rossoneri, kèm tùy chọn gia hạn thêm một năm. Anh được kỳ vọng sẽ lấp đầy khoảng trống mà Sandro Tonali để lại ở khu vực trung tuyến. HLV Conceicao đánh giá cao khả năng càn quét và chuyền dài của tân binh.\r\n\r\nGiám đốc thể thao Moncada của AC Milan chia sẻ: 'Đây là một cơ hội thị trường tuyệt vời. Chúng tôi có được một cầu thủ chất lượng cao mà không mất phí chuyển nhượng. Cậu ấy sẽ mang đến sự lựa chọn chất lượng cho hàng tiền vệ của chúng tôi'. Với sự bổ sung này, AC Milan hy vọng sẽ cạnh tranh sòng phẳng với Inter và Juventus trong cuộc đua Scudetto.",
                anhnoibat = "../image/anhMaBao10.jpg",
                theloai = 6,
                ngaydang = new DateTime(2026, 4, 11),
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