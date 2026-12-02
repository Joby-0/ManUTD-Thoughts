namespace Models.DTOs;

public class PostRequest
{
    public string Title { get; set; }
    public string Content { get; set; }
    public int AuthorId { get; set; }
}

public class PostResponse
{
    public bool Success { get; set; }
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AuthorId { get; set; }
}