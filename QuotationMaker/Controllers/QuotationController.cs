using Microsoft.AspNetCore.Mvc;
using QuotationMaker.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuotationMaker.Controllers
{
    public class QuotationController : Controller
    {
        private readonly Quotation_DAL _dal;

        public QuotationController(Quotation_DAL dal)
        {
            _dal = dal;
        }

        #region "Requestors"
        [HttpGet]
        public IActionResult GetRequestors()
        {
            try
            {
                var requestors = _dal.GetAllRequestors();
                return Ok(requestors); // equivalent of Json(...AllowGet)
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

        #region "Items"
        [HttpGet]
        public IActionResult GetItems()
        {
            try
            {
                var items = _dal.GetAllItems();
                return Ok(items); // equivalent of Json(...AllowGet)
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

        #region "Labor"
        [HttpGet]
        public IActionResult GetLabor()
        {
            try
            {
                var labors = _dal.GetAllLabor();
                return Ok(labors); // equivalent of Json(...AllowGet)
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion
    }
}
