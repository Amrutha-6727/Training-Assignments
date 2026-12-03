using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PO.Models;
    public class Customer : Person
 {
        [Key]
        public int CustomerId { get; set; }
    public ICollection<Order> Orders { get; set; }
       = new List<Order>();

}


