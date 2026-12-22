
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESAD_CS_R72_M_08_Core_D009_Ecommerce.Models;

public class SalesItemsController : Controller
{
    private readonly ShopDbContext _context;

    public SalesItemsController(ShopDbContext context)
    {
        _context = context;
    }

    // GET: SALESITEMS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.SalesItems.ToListAsync());
    }

    // GET: SALESITEMS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salesitem = await _context.SalesItems
            .FirstOrDefaultAsync(m => m.Id == id);
        if (salesitem == null)
        {
            return NotFound();
        }

        return View(salesitem);
    }

    // GET: SALESITEMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SALESITEMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,SalesOrderId,SalesOrder,UnitPrice,Quantity,ProductId,Product")] SalesItem salesitem)
    {
        if (ModelState.IsValid)
        {
            _context.Add(salesitem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(salesitem);
    }

    // GET: SALESITEMS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salesitem = await _context.SalesItems.FindAsync(id);
        if (salesitem == null)
        {
            return NotFound();
        }
        return View(salesitem);
    }

    // POST: SALESITEMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,SalesOrderId,SalesOrder,UnitPrice,Quantity,ProductId,Product")] SalesItem salesitem)
    {
        if (id != salesitem.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(salesitem);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalesItemExists(salesitem.Id))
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
        return View(salesitem);
    }

    // GET: SALESITEMS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var salesitem = await _context.SalesItems
            .FirstOrDefaultAsync(m => m.Id == id);
        if (salesitem == null)
        {
            return NotFound();
        }

        return View(salesitem);
    }

    // POST: SALESITEMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var salesitem = await _context.SalesItems.FindAsync(id);
        if (salesitem != null)
        {
            _context.SalesItems.Remove(salesitem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SalesItemExists(int? id)
    {
        return _context.SalesItems.Any(e => e.Id == id);
    }
}
