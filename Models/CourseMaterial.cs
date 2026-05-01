using System;
using System.Collections.Generic;

namespace SOAPPRODUCEWEBSERVICE.Models;

public partial class CourseMaterial
{
    public int Id { get; set; }

    public int Fkcourseid { get; set; }

    public string Modulename { get; set; } = null!;

    public string Material { get; set; } = null!;

    public string? Refpdfpath { get; set; }

    public virtual Coursemaster Fkcourse { get; set; } = null!;
}
