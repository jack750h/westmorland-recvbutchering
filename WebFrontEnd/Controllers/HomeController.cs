using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class HomeController : Controller
    {
        private readonly HomeService service = new HomeService();

        public ActionResult Index()
        {
            ViewBag.CurrentLot = "";
            return View(new ScannedBarcode());

        }

        [HttpPost]
        public ActionResult Index(ScannedBarcode info)
           //public ActionResult Index1(ScannedBarcode info)
        {

            if (info.Barcode.Length > 0)
            {
                if (info.LotNumber != null)
                {
                    if (info.LotNumber.Length > 0)
                    {
                        if (!service.AssignLotToPallet(info.Barcode, info.LotNumber))
                        {
                            ViewBag.Msg = "Something Went Wrong, Contact Advatek System!";
                        }
                        else
                        {
                            ViewBag.MsgSuccess = info.LotNumber + " assigned successfully!";
                        }

                        ViewBag.CurrentLot = "Current lot: " + info.LotNumber;
                        info = new ScannedBarcode();

                        ModelState.Clear();
                        
                        return View(info);
                    }
                }

                List<SerialInfo> Currentinfo = service.GetCurrentSerialInfo();

                List<SerialInfo2> Newinfo = service.GetNewSerialInfo(info.Barcode);

                if (Currentinfo != null && Newinfo != null && Currentinfo.Count > 0 && Newinfo.Count > 0)
                {
                    if (Currentinfo[0].SuplierID != Newinfo[0].SuplierID)
                    {
                        ViewBag.CurrentLot = "Current lot: " + Currentinfo[0].LotNo;
                        ViewBag.PreviousLot = Currentinfo[0].LotNo;
                        ViewBag.CurrentSerial = info.Barcode;
                        ViewBag.Msg = "This Pallet does not belong to the Suplier from the previous Pallet";
                        ViewBag.MsgStatus = 1;
                    }
                    else
                    {
                        ViewBag.CurrentLot = "Current lot: " + Currentinfo[0].LotNo;
                        ViewBag.PreviousLot = Currentinfo[0].LotNo;
                        ViewBag.CurrentSerial = info.Barcode;
                        ViewBag.Msg = "Assign to " + Currentinfo[0].LotNo + " or assign a new lot# ?";
                        ViewBag.MsgStatus = 2;
                    }
                }
                else
                {

                    //ViewBag.CurrentLot = "Current lot: " + Currentinfo[0].LotNo;
                    //ViewBag.PreviousLot = Currentinfo[0].LotNo;
                    ViewBag.CurrentLot = "Current lot: " ;
                    ViewBag.PreviousLot = "";
                    ViewBag.CurrentSerial = info.Barcode;
                    ViewBag.MsgStatus = 3;
                    
                }
            }

            return View(info);
        }


        public ActionResult AssignPreviousLot(string returnSerial, string returnLot)
        {
            if (returnSerial.Length > 0)
            {
                if (!service.AssignLotToPallet(returnSerial, returnLot))
                {
                    ViewBag.Msg = "Something Went Wrong, Contact Advatek System!";
                }
                else
                {
                    ViewBag.MsgSuccess = returnLot + " assigned successfully!";
                }

                ViewBag.CurrentLot = "Current lot: " + returnLot;

            }
            return View("index", new ScannedBarcode());
        }


    }
}