using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SerialInfo
    {

        public int SuplierID { get; set; }

        public string SerialNo { get; set; } = string.Empty;

        public String LotNo { get; set; } = string.Empty;

        public int ReceivingID { get; set; }

    }
}