using ESAD_CS_R72_M_08_Core_D009_Ecommerce.Helper;
using ESAD_CS_R72_M_08_Core_D009_Ecommerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESAD_CS_R72_M_08_Core_D009_Ecommerce.Controllers
{
    public class ShoppingController : Controller
    {
        private readonly ShopDbContext db;
        public ShoppingController(ShopDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            return View(db.Products.ToList());
        }

        [HttpPost]
        public IActionResult AddToCart(int pId, double qty)
        {
            bool itemFound = false;
            string msg = "";
            if (pId > 0 && qty > 0)
            {
                var prod = db.Products.FirstOrDefault(p => p.Id == pId);
                if (prod != null)
                {
                    List<Product> items = new List<Product>();
                    var xItems = HttpContext.Session.GetObject<List<Product>>("cart");
                    if (xItems != null)
                    {
                        foreach (var item in xItems)
                        {
                            if (pId == item.Id)
                            {
                                item.Quantity += qty;
                                itemFound = true;
                                msg = "Item already added, new qty is added!!!";
                            }
                            items.Add(item);
                        }
                        if (!itemFound)
                        {
                            prod.Quantity = qty;
                            items.Add(prod);
                            msg = "New item is added with existing items!!!";
                        }
                        HttpContext.Session.SetObject<List<Product>>("cart", items);
                    }
                    else
                    {
                        prod.Quantity = qty;
                        items.Add(prod);
                        HttpContext.Session.SetObject<List<Product>>("cart", items);
                        msg = "New Item is added to empty cart!!";
                    }
                }
                else
                {
                    msg = "Item Not found!!!!";
                }
            }
            else
            {
                msg = "Item id or qty could not be zero!!!";
            }
            TempData["msg"] = msg;
            return RedirectToAction("Index");
        }

        public IActionResult ShowCart()
        {
            List<Product> items = HttpContext.Session.GetObject<List<Product>>("cart");
            if (items != null && items.Count != 0)
            {
                return View(items);
            }
            return View(new List<Product>());
        }
    }
}
