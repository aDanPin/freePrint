using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace OpenPrint.Server;

public partial class Printer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string OwnerId { get; set; } = null!;

    public Point Location { get; set; } = null!;

    public short Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
