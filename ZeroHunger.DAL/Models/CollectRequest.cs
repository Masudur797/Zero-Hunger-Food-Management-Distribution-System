using System.ComponentModel.DataAnnotations;

using System;
using System.Collections.Generic;

namespace ZeroHunger.DAL.Models;

public partial class CollectRequest
{


    
    public int RequestId { get; set; }



    [Required]
    public int RestaurantId { get; set; }


    public int? EmployeeId { get; set; }


    [Required]
    public DateTime RequestDate { get; set; }


    [Required]
    [StringLength(300)]
    public string FoodDescription { get; set; } = null!;


    [Required]
    [Range(1, 100000)]
    public int Quantity { get; set; }


    [Required]

    public DateTime PreserveUntil { get; set; }

   
    public string Status { get; set; } = null!;

    public virtual ICollection<Distribution> Distributions { get; set; } = new List<Distribution>();

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<FoodItem> FoodItems { get; set; } = new List<FoodItem>();

    public virtual Restaurant Restaurant { get; set; } = null!;
}
