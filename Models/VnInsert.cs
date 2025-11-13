using System;
using System.Collections.Generic;

namespace QueueSpecialClinicApi.Models;

public partial class VnInsert
{
    public string Vn { get; set; } = null!;

    public string? ClinicList { get; set; }

    public string? HosGuid { get; set; }
}
