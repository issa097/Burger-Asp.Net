using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using temp1.Models;

namespace temp1.Controllers
{
    public class TableBookingsController : Controller
    {
        private readonly YazanContext _context;

        public TableBookingsController(YazanContext context)
        {
            _context = context;
        }

        // GET: TableBookings
        public async Task<IActionResult> Index()
        {
            return View(await _context.TableBookings.ToListAsync());
        }

        // GET: TableBookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tableBooking = await _context.TableBookings
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (tableBooking == null)
            {
                return NotFound();
            }

            return View(tableBooking);
        }

        // GET: TableBookings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TableBookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,Name,Phone,Email,Persons,BookingDate,CreatedAt")] TableBooking tableBooking)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tableBooking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Create));
            }
            return View(tableBooking);
        }

        // GET: TableBookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tableBooking = await _context.TableBookings.FindAsync(id);
            if (tableBooking == null)
            {
                return NotFound();
            }
            return View(tableBooking);
        }

        // POST: TableBookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,Name,Phone,Email,Persons,BookingDate,CreatedAt")] TableBooking tableBooking)
        {
            if (id != tableBooking.BookingId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tableBooking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TableBookingExists(tableBooking.BookingId))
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
            return View(tableBooking);
        }

        // GET: TableBookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tableBooking = await _context.TableBookings
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (tableBooking == null)
            {
                return NotFound();
            }

            return View(tableBooking);
        }

        // POST: TableBookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tableBooking = await _context.TableBookings.FindAsync(id);
            if (tableBooking != null)
            {
                _context.TableBookings.Remove(tableBooking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TableBookingExists(int id)
        {
            return _context.TableBookings.Any(e => e.BookingId == id);
        }
    }
}
