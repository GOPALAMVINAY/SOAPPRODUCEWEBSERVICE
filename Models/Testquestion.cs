using System;
using System.Collections.Generic;

namespace SOAPPRODUCEWEBSERVICE.Models;

public partial class Testquestion
{
    public int Id { get; set; }

    public int? Fktestid { get; set; }

    public string? Question { get; set; }

    public string? Answer1 { get; set; }

    public string? Answer2 { get; set; }

    public string? Answer3 { get; set; }

    public string? Answer4 { get; set; }

    public int? Correctanswer { get; set; }

    public string? Explaination { get; set; }

    public virtual Testmaster? Fktest { get; set; }
}
