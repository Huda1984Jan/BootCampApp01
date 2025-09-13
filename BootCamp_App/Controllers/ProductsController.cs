using BootCamp_App.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BootCamp_App.Models;

namespace BootCamp_App.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDBContext _context;
        public ProductsController(AppDBContext context)
        {
            _context = context;
        }
        // GET: Products
        public IActionResult Index()
        {
            //IEnumerable<Product> Products = _context.Products.ToList();
            var products = _context.Products
                                     .Include(p => p.Category) // نجيب التصنيف مع المنتج
                                     .AsNoTracking()
                                     .ToList();
            return View(products);
            
        }
        // GET: Products
        [HttpGet]
        public IActionResult GetAllProduct(int? id)
        {
            IEnumerable<Product> Products = _context.Products.ToList();
            return View(Products);
        }
        //***********************************************************//
        // GET: Products/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product Product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(Product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(Product);
        }
        //***********************************************************//
        // GET: Products/Edit
        public IActionResult Edit(int id)
        {

            var Product = _context.Products.Find(id);
            if (Product == null)
            {
                return NotFound();
            }
            return View(Product);
        }
        [HttpPost]
        public IActionResult Edit(Product Product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(Product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(Product);
        }
        //***********************************************************//
        // GET: Products/Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var Product = _context.Products.Find(id);
            if (Product == null)
            {
                return NotFound();
            }
            return View(Product);
        }
        [HttpPost]
        [HttpPost, ActionName("DeleteConfirmed")]

        public IActionResult DeleteConfirmed(int id)
        {
            var Product = _context.Products.Find(id);
            if (Product == null)
                return NotFound();

            _context.Products.Remove(Product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}

