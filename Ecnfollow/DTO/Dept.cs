using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecnfollow.DTO
{
    public class Dept
    {
        public Dept(string id, string tenphong)
        {
            this.Id = id;
            this.Phongban = tenphong;
           


        }

        public Dept(DataRow row)
        {
            this.Id = row["id"].ToString();
            this.Phongban = row["dept"].ToString();
         

        }
        private string id;
        public string Id { get => id; set => id = value; }
        public string Phongban { get => phongban; set => phongban = value; }

        private string phongban;
    }
}
