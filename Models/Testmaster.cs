using System;
using System.Collections.Generic;

namespace SOAPPRODUCEWEBSERVICE.Models;

public partial class Testmaster
{
    public int Id { get; set; }

    public int? Fkcourseid { get; set; }

    public string? Testname { get; set; }

    public int? Duration { get; set; }

    public int? Totalquestions { get; set; }

    public virtual Coursemaster? Fkcourse { get; set; }

    public virtual ICollection<Testquestion> Testquestions { get; set; } = new List<Testquestion>();
}
