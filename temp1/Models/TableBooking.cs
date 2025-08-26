using System;
using System.Collections.Generic;

namespace temp1.Models;

public partial class TableBooking
{
    public int BookingId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public int? Persons { get; set; }

    public DateOnly? BookingDate { get; set; }

    public DateTime? CreatedAt { get; set; }
}
