using System;
using System.Collections.Generic;

namespace APIs.Models;

public partial class Account
{
    public int RefId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool? Active { get; set; }

    public string Type { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? AKey { get; set; }
}
