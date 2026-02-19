using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SharedKernel;

public enum City
{
    [Display(Name = "Unknown")]
    Unknown = 1,
    [Display(Name = "Zagreb")]
    Zagreb = 2,
    [Display(Name = "Split")]
    Split = 3,
    [Display(Name = "Belgrade")]
    Belgrade = 4,
    [Display(Name = "Novi Sad")]
    NoviSad = 5
}
