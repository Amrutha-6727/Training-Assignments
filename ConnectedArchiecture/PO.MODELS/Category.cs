using System;
using System.Collections.Generic;
using System.Text;

namespace PO.MODELS;

public class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
