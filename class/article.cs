using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BTL
{
    public class article
    {
        public int mabaibao { get; set; } // ID bài báo dùng để mở trang detail
        public string tieude { get; set; }
        public string tomtat { get; set; }
        public string noidung { get; set; }
        public string anhnoibat { get; set; }
        public int theloai { get; set; } // ID thể loại dùng để lọc theo danh mục

        public DateTime ngaydang { get; set; }

    }
}