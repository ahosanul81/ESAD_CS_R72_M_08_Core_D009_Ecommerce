
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESAD_CS_R72_M_08_Core_D009_Ecommerce.Models;

public class SalesOrdersController : Controller
{
    private readonly ShopDbContext _context;

    public SalesOrdersController(ShopDbContext context)
    {
        _context = context;
    }

    // GET: SALESORDERS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.SalesOrders.ToListAsync());
    }

    // GET: SALESORDERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salesorder = await _context.SalesOrders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (salesorder == null)
        {
            return NotFound();
        }

        return View(salesorder);
    }

    // GET: SALESORDERS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SALESORDERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,OrderNo,OrderDate,CustomerId,Customer,SalesItems")] SalesOrder salesorder)
    {
        if (ModelState.IsValid)
        {
            _context.Add(salesorder);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(salesorder);
    }

    // GET: SALESORDERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salesorder = await _context.SalesOrders.FindAsync(id);
        if (salesorder == null)
        {
            return NotFound();
        }
        return View(salesorder);
    }

    // POST: SALESORDERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,OrderNo,OrderDate,CustomerId,Customer,SalesItems")] SalesOrder salesorder)
    {
        if (id != salesorder.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(salesorder);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalesOrderExists(salesorder.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(salesorder);
    }

    // GET: SALESORDERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salesorder = await _context.SalesOrders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (salesorder == null)
        {
            return NotFound();
        }

        return View(salesorder);
    }

    // POST: SALESORDERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var salesorder = await _context.SalesOrders.FindAsync(id);
        if (salesorder != null)
        {
            _context.SalesOrders.Remove(salesorder);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SalesOrderExists(int? id)
    {
        return _context.SalesOrders.Any(e => e.Id == id);
    }
}
