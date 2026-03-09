using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class Cart
{
    public int Id { get; set; }
    [ForeignKey("Table")]
    public int TableNumber { get; set; }
    public Table Table { get; set; }
    public List<CartItem> Items { get; set; }= new List<CartItem>();
    public int TotalAmount { get; set; }
}
