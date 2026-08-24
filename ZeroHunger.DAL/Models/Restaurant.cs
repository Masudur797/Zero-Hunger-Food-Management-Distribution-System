
using System.ComponentModel.DataAnnotations;

using System;
using System.Collections.Generic;

namespace ZeroHunger.DAL.Models;



public partial class Restaurant


{
    public int RestaurantId { get; set; }


    [Required]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    
    
    [Required]

    [StringLength(100)]
    public string Phone { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = null!;



    public virtual ICollection<CollectRequest> CollectRequests { get; set; } = new List<CollectRequest>();
}
