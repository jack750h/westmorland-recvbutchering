using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ScannedBarcode
    {
        public string Barcode { get; set; }
        public string LotNumber { get; set; }
        public DateTime? ProductionDate { get; set; }
    }
}
