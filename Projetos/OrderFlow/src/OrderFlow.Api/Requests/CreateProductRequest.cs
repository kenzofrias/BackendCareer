using System;
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Api.Requests;

public class CreateProductRequest
{
    [Required]
    public string Name { get; set; }

    [Range(0.01, 999999999)]
    public decimal Price { get; set; }
    
    [Range(0,100)]
    public int Stock { get; set; }
}