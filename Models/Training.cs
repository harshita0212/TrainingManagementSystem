using System;
using System.ComponentModel.DataAnnotations;

public class Training
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Title is required)")]
    public string Title { get; set; }

    public string Description { get; set; }

    [Required(ErrorMessage = "Date is required")]

    public DateTime Date { get; set; }
    public string Location { get; set; }
}