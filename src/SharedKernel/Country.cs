using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SharedKernel;

public enum Country
{
    [Display(Name = "Unknown")]
    Unknown = 1,
    [Display(Name = "Croatia")]
    Croatia = 2,
    [Display(Name = "Serbia")]
    Serbia = 3
}
