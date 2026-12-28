using System;
using System.Collections.Generic;
using System.Text;

namespace Flashcore.Core.Dtos;

public class CardResultDto
{
    public int CardId { get; set; }
    public bool IsKnown { get; set; }
    public double TimeSpent { get; set; } // Saniye cinsinden harcanan süre
}