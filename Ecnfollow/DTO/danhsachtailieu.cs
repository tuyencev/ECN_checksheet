using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecnfollow.DTO
{
   
        public class danhsachtailieu
        {
            public string soECN { get; set; }
            public string Model { get; set; }
            public string part { get; set; }
            public string Noidung { get; set; }
            public DateTime ngayphathanh { get; set; }
            public DateTime thoigianapdung { get; set; }
            public int? tiendo { get; set; }
            public string ruleky { get; set; }
            public bool? ketqua { get; set; }

        }
}
