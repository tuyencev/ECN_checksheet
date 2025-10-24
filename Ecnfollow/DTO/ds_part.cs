using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecnfollow.DTO
{
    public class ds_part
    {
        public string PartNo { get; set; }
        public string PartName { get; set; }
        public List<ds_thitruong> MarketInfos { get; set; } = new List<ds_thitruong>();
    }
}
