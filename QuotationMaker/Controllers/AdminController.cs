using Microsoft.AspNetCore.Mvc;
using QuotationMaker.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuotationMaker.Models;

namespace QuotationMaker.Controllers
{
    public class AdminController : Controller
    {

        private readonly Admin_DAL _dal;

        public AdminController(Admin_DAL dal)
        {
            _dal = dal;
        }

        #region "Requestor List"
        [HttpGet]
        public IActionResult GetRequestorList()
        {
            List<RequestorList> reqlist = _dal.GetRequestorList();
            return Json(reqlist);
        }
        #endregion

        #region "Item List"
        [HttpGet]
        public IActionResult GetItemList()
        {
            List<ItemList> itemlist = _dal.GetItemList();
            return Json(itemlist);
        }
        #endregion

        #region "Labor List"
        [HttpGet]
        public IActionResult GetLaborList()
        {
            List<LaborList> laborlist = _dal.GetLaborList();
            return Json(laborlist);
        }
        #endregion

        #region "Insert Requestor"
        [HttpPost]
        public JsonResult AddRequestor(string requestor, string department, string localNo)
        {
            bool success = _dal.AddRequestor(requestor, department, localNo);
            return Json(new { success = success });
        }
        #endregion

        #region "Delete Requestor"
        [HttpPost]
        public JsonResult DeleteRequestor(string requestor, string department, string localNo)
        {
            bool success = _dal.DeleteRequestor(requestor, department, localNo);
            return Json(new { success = success });
        }
        #endregion

        #region "Insert Item"
        [HttpPost]
        public JsonResult AddItem(string item, string rate)
        {
            bool success = _dal.AddItem(item, rate);
            return Json(new { success = success });
        }
        #endregion

        #region "Delete Item"
        [HttpPost]
        public JsonResult DeleteItem(string item, string rate)
        {
            bool success = _dal.DeleteItem(item, rate);
            return Json(new { success = success });
        }
        #endregion

        #region "Insert Labor"
        [HttpPost]
        public JsonResult AddLabor(string labor, string rate)
        {
            bool success = _dal.AddLabor(labor, rate);
            return Json(new { success = success });
        }
        #endregion

        #region "Delete Labor"
        [HttpPost]
        public JsonResult DeleteLabor(string labor, string rate)
        {
            bool success = _dal.DeleteLabor(labor, rate);
            return Json(new { success = success });
        }
        #endregion

    }
}
