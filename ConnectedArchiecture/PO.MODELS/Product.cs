using System;
using System.Collections.Generic;
using System.Text;

namespace PO.MODELS;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public int EmpId { get; set; }

}
