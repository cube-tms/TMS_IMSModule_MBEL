using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using TMS_IMSModule.ApiServices;
using TMS_IMSModule.Models;

namespace TMS_IMSModule.Controllers
{
    public class IMSController : Controller
    {
        Global global = new Global();
        WebServiceManager apiCall = new WebServiceManager();
        Transaction_Details tran_detai = new Transaction_Details();
        public static AppSettingsReader appread = new AppSettingsReader();
        public static string NasIP = appread.GetValue("NasIP", "string".GetType()).ToString();
        public static string UserName = appread.GetValue("UserName", "string".GetType()).ToString();
        public static string ImgDriveFld = appread.GetValue("ImgDriveFld", "string".GetType()).ToString();
        public static string ImgUrl = appread.GetValue("ImgUrl", "string".GetType()).ToString();

        [HttpGet]
        public async Task<ActionResult> IMS_Module()
        {
            var result = await apiCall.ExecuteQueryAPI1("sp_GetAllTollInformation", null);
            DataSet ds = result.Data;
            return View(ds);
        }

        public async Task<ActionResult> TcDetails()
        {
            try
            {
                string query = string.Empty;
                string Date = Request.Form["Date"];
                string Shift = Request.Form["Shift"];
                string Lane = Request.Form["Lane"];
                global.CreateLog("old--->" + Date);
                if (Shift == "0" && Lane == "All")
                {
                    query = "select distinct User_id from [TransactionDetail] where  TDate ='" + Date + "'";
                }
                else if (Shift == "0" && Lane != "All")
                {
                    query = "select distinct User_id from [TransactionDetail] where  TDate ='" + Date + "' and LaneNumber  ='" + Lane + "'";
                }
                else if (Shift != "0" && Lane == "All")
                {
                    query = "select distinct User_id from [TransactionDetail] where [Shift] ='" + Shift + "' and TDate ='" + Date + "'";
                }
                else
                {
                    query = "select distinct User_id from [TransactionDetail] where [Shift] ='" + Shift + "' and TDate ='" + Date + "' and LaneNumber  ='" + Lane + "'";
                }
                var result = await apiCall.ExecuteDataTableAPI(query);
                DataSet ds = result.Data;
                var empList = ds.Tables[0].AsEnumerable().Select(dataRow => new { User_id = dataRow.Field<string>("User_id") }).ToList();
                return Json(empList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                global.CreateLog(ex.ToString());
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> getoverridedetails()
        {
            var jou = Request.Form["jou"];
            var pay = Request.Form["pay"];
            var amt = Request.Form["amt"];
            var avc = Request.Form["avc"];
            if (amt == "")
            {
                amt = "0";
            }
            if (pay == "Exempt")
            {
                amt = "0";
            }
            DataSet ds = await tran_detai.getOverride(jou, pay, amt, avc);
            var list = ds.Tables[0].AsEnumerable().Select(dataRow => new { ShortDesc = dataRow.Field<string>("ShortDesc") }).ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public async Task<ActionResult> UserDatalist()
        {
            DataSet ds;
            List<Transaction_Details> obj = new List<Transaction_Details>();
            try
            {
                string Date = Request.Form["Date"];
                string Shift = Request.Form["Shift"];
                string Lane = Request.Form["Lane"];
                string Payment = Request.Form["Payment"];
                string Journey = Request.Form["Journey"];
                string TC = Request.Form["TC"];
                string operatorclass = Request.Form["operatorclass"];
                string AVC = Request.Form["AVC"];
                string filter = Request.Form["filter"];
                string Transaction_ID = Request.Form["TransactionID"];
                string Veh_Number = Request.Form["VehNumber"];
                string FromDate = Request.Form["FromDate"];
                string ToDate = Request.Form["ToDate"];
                string BankId = Request.Form["BankId"];
                string TagId = Request.Form["TagId"];
                ds = await tran_detai.FormDetails(Date, Shift, Lane, Payment, Journey, TC, operatorclass, AVC, filter, Transaction_ID, Veh_Number,BankId,TagId ,FromDate, ToDate);

                foreach (DataRow item in ds.Tables[0].Rows)
                {
                    Transaction_Details list = new Transaction_Details();
                    list.TransactionID = item["TransactionID"].ToString();
                    list.Veh_type = item["Veh_type"].ToString();
                    list.LaneNumber = item["LaneNumber"].ToString();
                    list.User_id = item["User_id"].ToString();
                    list.TDate = DateTime.Parse(item["TDate"].ToString());
                    list.TTime = item["TTime"].ToString();
                    list.AVC_Class = item["AVC_Class"].ToString();
                    list.MethodOfPay = item["MethodOfPay"].ToString();
                    list.VehicleNumber = item["VehicleNumber"].ToString();
                    list.Fare = decimal.Parse(item["Fare"].ToString());
                    list.Shift = int.Parse(item["Shift"].ToString());
                    list.JourneyType = item["JourneyType"].ToString();
                    list.TCAxles = item["TCAxles"].ToString();
                    list.OverLoadedFare = decimal.Parse(item["OverLoadedFare"].ToString());
                    list.PenaltyFare = decimal.Parse(item["PenaltyFare"].ToString());
                    list.TransactionDescription = item["TransactionDescription"].ToString();
                    list.TagID = item["TagID"].ToString();
                    list.OverrideReason = item["OverrideReason"].ToString();
                    list.OperationType = item["OperationType"].ToString();
                    list.OverrideClass = item["OverrideClass"].ToString();
                    list.IsDeleted = item["IsDeleted"].ToString();
                    list.AVCAxles = item["AVCAxles"].ToString();
                    list.WIMweight = item["WIMweight"].ToString();
                    list.PermisibleWeight = item["PermisibleWeight"].ToString();
                    list.ResponceClass = item["Bank_VClass"].ToString();
                    list.WimAxles = item["WimAxles"].ToString();
                    list.StaticWimWeight = item["StaticWimWeight"].ToString();
                    list.localtag = item["LocalTagInfo"].ToString();
                    list.TFTime = item["TFTime"].ToString();
                    list.ValidatorRemark = item["ValidatorRemark"].ToString();
                    list.ANPRNumber = item["ANPRNumber"].ToString();
                    list.FSValidation = item["FSValidation"].ToString();
                    list.SSValidation = item["SSValidation"].ToString();
                    list.FSValidatorID = item["FSValidatorID"].ToString();
                    list.SSValidatorID = item["SSValidatorID"].ToString();
                    list.UPITranId = item["UPITranId"].ToString();
                    list.UPIRefId = item["UPIRefId"].ToString();
                    obj.Add(list);
                }
            }
            catch (Exception ex)
            {
                global.CreateLog(ex.ToString());
            }
            var jsonResult = Json(obj.ToList(), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //[HttpPost]
        //public ActionResult selectDate()
        //{
        //    try
        //    {
        //        string transaction_id = Request.Form["TransactionID"];
        //        string date = Request.Form["Date"];
        //        string lane = Request.Form["Lane"];
        //        string methodofpay = Request.Form["PaymentMethod"];
        //        string back_Image = string.Empty;
        //        string AVC_Image = string.Empty;
        //        string wim_image = string.Empty;
        //        string back_video = string.Empty;
        //        string front_image = string.Empty;
        //        string front_video = string.Empty;
        //        string profiler_image = string.Empty;
        //        string id_Image = string.Empty;
        //        string result = string.Empty;
        //        string sid_image = string.Empty;
        //        DateTime tranda = Convert.ToDateTime(date);
        //        DateTime todaydat = DateTime.Now;
        //        int diffday = (todaydat - tranda).Days;
        //        int month = tranda.Month;
        //        int year = tranda.Year;
        //        if (diffday > 4)
        //        {
        //            string monthname = "";
        //            if (month == 1)
        //                monthname = "January";
        //            if (month == 2)
        //                monthname = "February";
        //            if (month == 3)
        //                monthname = "March";
        //            if (month == 4)
        //                monthname = "April";
        //            if (month == 5)
        //                monthname = "May";
        //            if (month == 6)
        //                monthname = "June";
        //            if (month == 7)
        //                monthname = "July";
        //            if (month == 8)
        //                monthname = "August";
        //            if (month == 9)
        //                monthname = "September";
        //            if (month == 10)
        //                monthname = "October";
        //            if (month == 11)
        //                monthname = "November";
        //            if (month == 12)
        //                monthname = "December";
        //            using (NetworkShareAccesser.Access(NasIP, UserName, "Administrator", "Cube@Cyber16"))
        //            {
        //                back_Image = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_B" + ".JPG";
        //                AVC_Image = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_A" + ".JPG";
        //                wim_image = ImgDriveFld + @"\Compressed_LaneData\Wim Image\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_S" + ".JPG";
        //                back_video = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_B" + ".mp4";
        //                front_image = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_F" + ".JPG";
        //                if (methodofpay == "Violation")
        //                {
        //                    front_video = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_Violation" + ".mp4";
        //                }
        //                else
        //                {
        //                    front_video = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_F" + ".mp4";
        //                }
        //                sid_image = ImgDriveFld + @"\Compressed_LaneData\Wim Image\" /*+ lane + @"\" + "IdProof"*/ + @"\" + year + @"\" + monthname + @"\" + date + @"\" + "SId_" + transaction_id + ".JPG";
        //                id_Image = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + "IdProof" + @"\" + year + @"\" + monthname + @"\" + date + @"\" + "Id_" + transaction_id + ".JPG";
        //                profiler_image = ImgDriveFld + @"\Compressed_LaneData\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_profiler" + ".JPG";
        //            }
        //        }
        //        else
        //        {
        //            back_Image = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_B" + ".JPG";
        //            AVC_Image = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_A" + ".JPG";
        //            wim_image = @"C:\LANE DATA\Wim Image\" + date + @"\" + transaction_id + "_S" + ".JPG";
        //            back_video = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_B" + ".mp4";
        //            front_image = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_F" + ".JPG";
        //            sid_image = @"C:\LANE DATA\Wim Image\" + date + @"\" + "SId_" + transaction_id + ".JPG";
        //            if (methodofpay == "Violation")
        //            {
        //                front_video = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_Violation" + ".mp4";
        //            }
        //            else
        //            {
        //                front_video = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_F" + ".mp4";
        //            }
        //            id_Image = @"C:\LANE DATA\" + lane + @"\" + "IdProof" + @"\" + date + @"\" + "Id_" + transaction_id + ".JPG";
        //            profiler_image = @"C:\LANE DATA\" + lane + @"\" + date + @"\" + transaction_id + "_profiler" + ".JPG";
        //        }
        //        List<Media_data> senddata = new List<Media_data>();
        //        if (System.IO.File.Exists(back_Image))
        //        {
        //            result = convertin64(back_Image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Back_Image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Back_Image",
        //                media_string = "Not_Found"
        //            });
        //        }

        //        if (System.IO.File.Exists(AVC_Image))
        //        {
        //            result = convertin64(AVC_Image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "AVC_Image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "AVC_Image",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(wim_image))
        //        {
        //            result = convertin64(wim_image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "wim_image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "wim_image",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(back_video))
        //        {
        //            result = convertin64(back_video);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Back_Video",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Back_Video",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(front_image))
        //        {
        //            result = convertin64(front_image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Front_Image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Front_Image",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(front_video))
        //        {
        //            result = convertin64(front_video);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Front_Video",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Front_Video",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(profiler_image))
        //        {
        //            result = convertin64(profiler_image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Profiler_Image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Profiler_Image",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(id_Image))
        //        {
        //            result = convertin64(id_Image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Id_Image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "Id_Image",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        if (System.IO.File.Exists(sid_image))
        //        {
        //            result = convertin64(sid_image);
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "sid_image",
        //                media_string = result
        //            });
        //        }
        //        else
        //        {
        //            senddata.Add(new Media_data
        //            {
        //                media_name = "sid_image",
        //                media_string = "Not_Found"
        //            });
        //        }
        //        return Json(senddata.ToList(), JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        global.CreateLog("Image: " + ex.ToString());
        //        return Json("", JsonRequestBehavior.AllowGet);
        //    }
        //}

        //public string convertin64(string path)
        //{
        //    string result = string.Empty;
        //    FileStream objfilestream = new FileStream(path, FileMode.Open, FileAccess.Read);
        //    int len = (int)objfilestream.Length;
        //    Byte[] documentcontents = new Byte[len];
        //    objfilestream.Read(documentcontents, 0, len);
        //    objfilestream.Close();
        //    result = Convert.ToBase64String(documentcontents);
        //    return result;
        //}

        //Added by Anil
        //for f2 image
        [HttpPost]
        public ActionResult selectDate()
        {
            try
            {
                string transaction_id = Request.Form["TransactionID"];
                string date = Request.Form["Date"];
                string lane = Request.Form["Lane"];
                string methodofpay = Request.Form["PaymentMethod"];

                string back_Image = string.Empty;
                string AVC_Image = string.Empty;
                string ANPR_Image = string.Empty;
                string back_video = string.Empty;
                string front_image = string.Empty;
                string front_video = string.Empty;
                string profiler_image = string.Empty;
                string id_Image = string.Empty;
                string sid_image = string.Empty;
                string stwim_image = string.Empty;

                List<Media_data> senddata = new List<Media_data>();

                DateTime tranda = Convert.ToDateTime(date);
                DateTime todaydat = DateTime.Now;
                int diffday = (todaydat - tranda).Days;
                int month = tranda.Month;
                int year = tranda.Year;
                string monthname = diffday > 4 ? GetMonthName(month) : string.Empty;

                if (diffday > 4)
                {
                    // Access via network share for older data
                    using (NetworkShareAccesser.Access(NasIP, UserName, "Administrator", "Cube@Cyber16"))
                    {
                        string basePath = ImgDriveFld + @"\" + lane + @"\" + year + @"\" + monthname + @"\" + date + @"\";
                        string ID_basePath = ImgDriveFld + @"\" + lane + @"\" + "IdProof" + @"\" + year + @"\" + monthname + @"\" + date + @"\";
                        global.CreateLog(ID_basePath);
                        global.CreateLog($"Base Path for Older Data: {basePath}");
                        back_Image = basePath + transaction_id + "_B.JPG";
                        AVC_Image = basePath + transaction_id + "_A.JPG";
                        ANPR_Image = basePath + transaction_id + "_VRN.JPG";
                        back_video = basePath + transaction_id + "_B.mp4";

                        // Updated logic for _F and _F2 image
                        if (methodofpay == "Violation" || methodofpay == "Fleet")
                        {
                            front_image = basePath + transaction_id + "_F1.JPG"; // _F image
                        }
                        else
                        {
                            front_image = basePath + transaction_id + "_F.JPG"; // Default to _F image
                        }

                        // Front video logic
                        if (methodofpay == "Violation")
                        {
                            front_video = basePath + transaction_id + "_Violation.mp4";
                        }
                        else if (methodofpay == "Fleet")
                        {
                            front_video = basePath + transaction_id + "_Fleet.mp4";
                        }
                        else
                        {
                            front_video = basePath + transaction_id + "_F.mp4";
                        }

                        sid_image = ImgDriveFld + @"\Wim Image\" + lane + @"\IdProof\" + year + @"\" + monthname + @"\" + date + @"\SId_" + transaction_id + ".JPG";
                        stwim_image = ImgDriveFld + @"\Wim Image\" + year + @"\" + monthname + @"\" + date + @"\" + transaction_id + "_S.JPG";
                        id_Image = ID_basePath + "Id_" + transaction_id + ".JPG";
                        profiler_image = basePath + transaction_id + "_profiler.JPG";
                        global.CreateLog($"ID Image:" + id_Image);
                    }
                }
                else
                {
                    // Paths for recent data (LANE DATA folder uses URL logic)
                    string basePath = $"{ImgUrl}/{lane}/{date}/";

                    back_Image = basePath + transaction_id + "_B.JPG";
                    AVC_Image = basePath + transaction_id + "_A.JPG";
                    ANPR_Image = basePath + transaction_id + "_VRN.JPG";

                    // Updated logic for _F and _F2 image
                    if (methodofpay == "Violation" || methodofpay == "Fleet")
                    {
                        front_image = basePath + transaction_id + "_F1.JPG"; // _F2 image
                    }
                    else
                    {
                        front_image = basePath + transaction_id + "_F.JPG"; // Default to _F1 image for dhmpl
                    }

                    if (methodofpay == "Violation")
                    {
                        front_video = basePath + transaction_id + "_Violation.mp4";
                    }
                    else if (methodofpay == "Fleet")
                    {
                        front_video = basePath + transaction_id + "_Fleet.mp4";
                    }
                    else
                    {
                        front_video = basePath + transaction_id + "_F.mp4";
                    }

                    sid_image = $"{ImgUrl}/Wim Image/{date}/SId_{transaction_id}.JPG";
                    stwim_image = $"{ImgUrl}/Wim Image/{date}/{transaction_id}_S.JPG";
                    //sid_image = $"{ImgUrl}/{Uri.EscapeDataString("Wim Image")}/{date}/SId_{transaction_id}.JPG";
                    //stwim_image = $"{ImgUrl}/{Uri.EscapeDataString("Wim Image")}/{date}/{transaction_id}_S.JPG";
                    //sid_image = $"{ImgUrl}/Wim%20Image/{date}/SId_{transaction_id}.JPG";
                    //stwim_image = $"{ImgUrl}/Wim%20Image/{date}/{transaction_id}_S.JPG";

                    id_Image = $"{ImgUrl}/{lane}/IdProof/{date}/Id_{transaction_id}.JPG";
                    profiler_image = $"{ImgUrl}/{lane}/IdProof/{date}/{transaction_id}_profiler.JPG";
                }

                // Add media files to the list
                senddata.Add(new Media_data { media_name = "Back_Image", media_string = FileExists(back_Image) });
                senddata.Add(new Media_data { media_name = "AVC_Image", media_string = FileExists(AVC_Image) });
                senddata.Add(new Media_data { media_name = "ANPR_Image", media_string = FileExists(ANPR_Image) });
                senddata.Add(new Media_data { media_name = "Back_Video", media_string = FileExists(back_video) });
                senddata.Add(new Media_data { media_name = "Front_Image", media_string = FileExists(front_image) });
                senddata.Add(new Media_data { media_name = "Front_Video", media_string = FileExists(front_video) });
                senddata.Add(new Media_data { media_name = "Profiler_Image", media_string = FileExists(profiler_image) });
                senddata.Add(new Media_data { media_name = "Id_Image", media_string = FileExists(id_Image) });
                senddata.Add(new Media_data { media_name = "sid_image", media_string = FileExists(sid_image) });
                senddata.Add(new Media_data { media_name = "stwim_image", media_string = FileExists(stwim_image) });
                //global.CreateLog($"Date Difference: {diffday}");

                //global.CreateLog($"Wim Image Path: {stwim_image}");
                //global.CreateLog($"SID IMAGE Path: {sid_image}");
                //global.CreateLog($"File Exists Check: {FileExists(front_image)}");

                return Json(senddata.ToList(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                global.CreateLog($"Error in SelectDateForCompressedLaneData: {ex.Message}");
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }

        // Helper Method to Check File Existence and Return URL or Not_Found
        private string FileExists(string fileUrl)
        {
            try
            {
                string localPath = string.Empty;

                // Check if the fileUrl is part of ImgUrl (local path logic)
                if (fileUrl.Contains(ConfigurationManager.AppSettings["ImgUrl"]))
                {
                    // Convert the fileUrl to a local path (adjust the root path)
                    localPath = fileUrl.Replace(ConfigurationManager.AppSettings["ImgUrl"], "C:\\LANE DATA").Replace("/", "\\");

                    // Check if file exists locally
                    if (System.IO.File.Exists(localPath))
                    {
                        return fileUrl; // Return the original URL if the file exists
                    }
                }
                // If not found in ImgUrl, check ImgDriveFld for network share access
                else if (fileUrl.Contains(ConfigurationManager.AppSettings["ImgDriveFld"]))
                {
                    using (NetworkShareAccesser.Access(NasIP, UserName, "Administrator", "Cube@Cyber16"))
                    {
                        // Convert the network share URL to a valid UNC path
                        localPath = fileUrl.Replace(ConfigurationManager.AppSettings["ImgDriveFld"], $"\\\\{NasIP}\\d$\\Compressed_LaneData").Replace("/", "\\");
                        global.CreateLog(localPath);
                        // Check if file exists in the network share path
                        if (System.IO.File.Exists(localPath))
                        {
                            return fileUrl; // Return the original URL if the file exists
                        }
                    }
                }

                // If the file doesn't exist or path is invalid, return "Not_Found"
                return "Not_Found";
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                global.CreateLog($"Error in FileExists method: {ex.Message}");
                return "Not_Found";
            }
        }



        // Helper Method to Get Month Name
        private string GetMonthName(int month)
        {
            // Ensure the month is valid (between 1 and 12)
            if (month >= 1 && month <= 12)
            {
                return new DateTime(1, month, 1).ToString("MMMM");
            }
            else
            {
                // Return an empty string or an error message if the month number is invalid
                return string.Empty;
            }
        }


        [HttpPost]
        public async Task<ActionResult> update_operation()
        {
            try
            {
                string Transaction_id = Request.Form["TransactionID"];
                string operation = Request.Form["Operation"];
                string OverloadAmount = Request.Form["OverLoadAmount"];
                string PenaltyAmount = Request.Form["PenaltyAmount"];
                string Reason = Request.Form["Reason"];
                string Vehiclefare = Request.Form["Vehiclefare"];
                string Ovr_veh_name = Request.Form["Ovr_veh_name"];
                string Ovr_jou_name = Request.Form["Ovr_jou_name"];
                string payment_method = Request.Form["payment_method"];
                string veh_Class = Request.Form["Veh_Class"];
                string jou_type = Request.Form["Journey_type"];
                string userid = Session["LoginId"].ToString();
                string avc_class = Request.Form["AVC_class"];
                string is_delete = Request.Form["IsDeleted"];
                string TDate = Request.Form["TDate"];
                string TC_User = Request.Form["TC_User"];
                string Shift = Request.Form["Shift"];
                string LocalTag = Request.Form["LocalTag"];
                string ResponceClass = Request.Form["ResponceClass"];
                string vehicleno = Request.Form["vehicleno"];
                int i;
                i = await tran_detai.Update_operation(Transaction_id, operation, OverloadAmount, PenaltyAmount, Reason, Vehiclefare, Ovr_veh_name, Ovr_jou_name, payment_method, veh_Class, jou_type, userid, avc_class, TDate, TC_User, Shift, LocalTag, ResponceClass, vehicleno);
                return Json(i, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                global.CreateLog(ex.ToString());
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }
    }
}