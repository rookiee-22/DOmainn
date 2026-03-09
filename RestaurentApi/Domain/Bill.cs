using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain;

public class Bill
{
    public int Id { get; set; }
    [ForeignKey("Table")]
    public int TableNumber { get; set; }
    public Table Table { get; set; }
    public DateTime CreatedDate { get; set; }= DateTime.Now;
    public List<Cart> CartItems { get; set; }= new List<Cart>();
    public int TotalAmount { get; set; }


}
