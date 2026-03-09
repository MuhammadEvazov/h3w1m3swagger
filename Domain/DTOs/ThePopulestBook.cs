using System;

namespace Domain.DTOs;

public class ThePopulestBook
{
     public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int TotalCopies { get; set; }
    public int TotalBorrowing { get; set; }
}
