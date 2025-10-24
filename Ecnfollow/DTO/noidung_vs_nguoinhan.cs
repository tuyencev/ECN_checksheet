using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecnfollow.DTO
{
    public class noidung_vs_nguoinhan
    {

        public string kyhan {  get; set; }
        public List<nguoi_nhan> nguoi { get; set;}=new List<nguoi_nhan>();
        public List<noidung_check> noidung_check { get; set; }=new List<noidung_check>();
    }
}
