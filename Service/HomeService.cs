using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class HomeService
    {
        private readonly HomeRepo repo;

        public HomeService()
        {
            repo = new HomeRepo();
        }
        public List<SerialInfo2> GetNewSerialInfo(string barcode)
        {
            return repo.GetNewSerialInfo(barcode);
        }
        
        public List<SerialInfo> GetCurrentSerialInfo()
        {
            return repo.GetCurrentSerialInfo();
        }

        public string GetSupplierName(int suplierID)
        { 
            return repo.GetSupplierName(suplierID);
        }

        public bool AssignLotToPallet(string serialNo, string lotNumber, DateTime? productionDate)
        {
            return repo.AssignLotToPallet(serialNo, lotNumber, productionDate);
        }
        
        public List<Lot> GetLotList()
        {
            return repo.GetLotList();
        }

    }
}
