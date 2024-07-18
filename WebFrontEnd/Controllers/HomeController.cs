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
            ViewBag.Reset = "0";
            ViewBag.ProductionDate = DateTime.Now;
            ViewBag.Lot = service.GetLotList();
            return View(new ScannedBarcode());

        }

        [HttpPost]
        public ActionResult Index(ScannedBarcode info, string LotName, DateTime? productionDate, string vBagReset, string vBagCurrentLot)
           //public ActionResult Index1(ScannedBarcode info)
        {
            ViewBag.CurrentLotName = vBagCurrentLot;
            ViewBag.Reset = vBagReset;
            ViewBag.ProductionDate = productionDate;
            ViewBag.Lot = service.GetLotList();
            ViewBag.CurrentBarcode = info.Barcode;
            ViewBag.Msg = "";
            if (productionDate != null)
            {
                info.ProductionDate = productionDate;
            }
            
            if (info.Barcode == null)
            {
                info = new ScannedBarcode();

                ModelState.Clear();
                ViewBag.Msg = "Scan a valid Barcode";
                return View(info);
            }

            if (ViewBag.Reset == "1")
            {
                if (LotName.Contains("Select"))
                {
                    
                    ViewBag.Msg = "Please Select a Lot #";
                    return View(info);
                }
            }

            ViewBag.Reset = "0";
            if (LotName != null)
            {
                if (LotName.Contains("LOT"))
                {
                    info.LotNumber = LotName;
                    ViewBag.CurrentLotName = LotName;
                }
                else
                {
                    if (ViewBag.CurrentLotName == "")
                    {
                        ViewBag.Msg = "Please Select a Lot #";
                        return View(info);
                    }
                    else
                    {
                        info.LotNumber = ViewBag.CurrentLotName;
                        LotName = ViewBag.CurrentLotName;
                    }
                    
                }
            }

            if (info.Barcode.Length == 13)
            {
                if (info.LotNumber != null)
                {
                    if (info.LotNumber.Length > 0)
                    {
                        if (vBagReset == "0")
                        {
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
                                    if (Currentinfo[0].ReceivingID != Newinfo[0].ReceivingID)
                                    {
                                        ViewBag.CurrentLot = "Current lot: " + Currentinfo[0].LotNo;
                                        ViewBag.PreviousLot = Currentinfo[0].LotNo;
                                        ViewBag.CurrentSerial = info.Barcode;
                                        ViewBag.Msg = "This Pallet does not belong to the Receiving ID from the previous Pallet";
                                        ViewBag.MsgStatus = 1;
                                    }
                                    else
                                    {
                                        if (vBagReset == "0")
                                        {
                                            ViewBag.CurrentLot = "Current lot: " + Currentinfo[0].LotNo;
                                            ViewBag.PreviousLot = Currentinfo[0].LotNo;
                                            ViewBag.CurrentSerial = info.Barcode;
                                            ViewBag.Msg = "Assign to " + Currentinfo[0].LotNo + " or assign a new lot# ?";
                                            ViewBag.MsgStatus = 2;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //ViewBag.CurrentLot = "Current lot: " + Currentinfo[0].LotNo;
                                //ViewBag.PreviousLot = Currentinfo[0].LotNo;
                                ViewBag.CurrentLot = "Current lot: ";
                                ViewBag.PreviousLot = "";
                                ViewBag.CurrentSerial = info.Barcode;
                                ViewBag.MsgStatus = 3;
                            }
                        }
                        if (ViewBag.Msg == "")
                        {
                            if (!service.AssignLotToPallet(info.Barcode, info.LotNumber, productionDate))
                            {
                                ViewBag.Msg = "Something Went Wrong, Contact Advatek System!";
                            }
                            else
                            {
                                ViewBag.MsgSuccess = info.LotNumber + " assigned successfully!";
                            }
                        }
                        ViewBag.CurrentLot = "Current lot: " + info.LotNumber;
                        info = new ScannedBarcode();

                        ModelState.Clear();

                        return View(info);
                    }
                }


            }
            else 
            {
                ViewBag.Msg = "This Barecode format is not accepted";
            }

            return View(info);
        }


        public ActionResult AssignPreviousLot(string returnSerial, string returnLot, DateTime? productionDate)
        {
            ViewBag.Reset = "0";
            ViewBag.ProductionDate = productionDate;
            ViewBag.Lot = service.GetLotList();

            if (returnSerial.Length > 0)
            {
                if (!service.AssignLotToPallet(returnSerial, returnLot, productionDate))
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
        
        public ActionResult ResetLot()
        {
            ViewBag.Reset = "1";
            ViewBag.ProductionDate = DateTime.Now;
            ViewBag.Lot = service.GetLotList();
            ModelState.Clear();
            return View("Index", new ScannedBarcode());
        }

    }
}