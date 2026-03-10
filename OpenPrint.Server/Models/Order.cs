using System;
using System.Collections.Generic;

namespace OpenPrint.Server;

public partial class Order
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public short PrinterId { get; set; }

    public string? Description { get; set; }

    public string? Filetoprint { get; set; }

    public DateTime CreatedAt { get; set; }

    public short Status { get; set; }
}
