using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24DH112651_Be2.Models.ViewModel
{
    public class StatisticsViewModel
    {
        public string LoaiHang { get; set; }
        public int SoLuong { get; set; }
        public decimal? GiaCaoNhat { get; set; }
        public decimal? GiaThapNhat { get; set; }
        public decimal? GiaTrungBinh { get; set; }
    }
}