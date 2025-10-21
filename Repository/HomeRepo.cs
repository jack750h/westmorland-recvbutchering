using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class HomeRepo
    {
        private readonly DataAccess db;

        public HomeRepo()
        {
            db = new DataAccess();
        }

        public List<SerialInfo2> GetNewSerialInfo(string barcode)
        {
            List<SerialInfo2> info = new List<SerialInfo2>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Barcode", SqlDbType.VarChar, 20, barcode, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetNewSerialInfo", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateSerial2Obj(row));
            }

            return info;

        }

        private static SerialInfo2 PopulateSerial2Obj(DataRow row)
        {
            return new SerialInfo2
            {
                SuplierID = Convert.ToInt32(row["SupplierID"]),
                SerialNo = row["SerialNo"].ToString(),
                ReceivingID = Convert.ToInt32(row["RecvID"])
            };
        }

        public List<SerialInfo> GetCurrentSerialInfo()
        {
            List<SerialInfo> info = new List<SerialInfo>();

            DataTable dt = db.GetData("spGetCurrentSerialInfo");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateSerialObj(row));
            }

            return info;

        }

        public string GetSupplierName(int supplierID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SupplierID", SqlDbType.Int, 0, supplierID, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetSupplierName", parms);

            if (dt.Rows.Count > 0)
                return dt.Rows[0][0].ToString(); // First column of first row

            return string.Empty;
        }


        private static SerialInfo PopulateSerialObj(DataRow row)
        {
            return new SerialInfo
            {
                SuplierID = Convert.ToInt32(row["SupplierID"]),
                SerialNo = row["SerialNo"].ToString(),
                LotNo = row["LotNo"].ToString(),
                ReceivingID = Convert.ToInt32(row["RecvID"])
            };
        }

        public List<Lot> GetLotList()
        {
            List<Lot> info = new List<Lot>();

            for (int i = 0; i < 11; i++)
            {
                if (i == 0)
                {
                    info.Add(PopulateFirstObj());
                }
                else
                {
                    info.Add(PopulateLotListObj(i));
                }
                
            }

            return info;

        }

        private static Lot PopulateLotListObj(int i)
        {
            return new Lot
            {
                LotID = i,
                LotName = "LOT " + Convert.ToString((i)),
            };
        }

        private static Lot PopulateFirstObj()
        {
            return new Lot
            {
                LotID = 0 ,
                LotName = "Select a Lot #",
            };
        }

        public bool AssignLotToPallet(string serialNo, string lotNo, DateTime? productionDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SerialNo", SqlDbType.VarChar, 20, serialNo, ParameterDirection.Input),
                new ParmStruct("@LotNo", SqlDbType.VarChar, 20, lotNo, ParameterDirection.Input),
                new ParmStruct("@ProductionDate", SqlDbType.DateTime, 0, productionDate, ParameterDirection.Input)
            };

            return db.SendData("spAssignLotToPallet", parms) > 0;
        }
    }
}
