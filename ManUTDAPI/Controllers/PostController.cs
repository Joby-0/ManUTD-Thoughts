namespace Controllers;

using Microsoft.AspNetCore.Mvc;
using Services;
using Models.DTOs;

[ApiController]
[Route("api/posts")]
public class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PostResponse>>> GetAll()
    {
        var posts = await _postService.GetAllPostsAsync();
        return Ok(posts);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PostResponse>> GetById(int id)
    {
        var post = await _postService.GetPostByIdAsync(id);
        return post is null ? NotFound() : Ok(post);
    }

    [HttpPost]
    public async Task<ActionResult<PostResponse>> Create([FromBody] PostRequest request)
    {
        var post = await _postService.CreatePostAsync(request);
        if (!post.Success)
        {
            return BadRequest("The specified author does not exist.");
        }

        return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PostResponse>> Update(int id, [FromBody] PostRequest request)
    {
        var post = await _postService.UpdatePostAsync(id, request);
        if (post is null)
        {
            return NotFound();
        }
        if (!post.Success)
        {
            return BadRequest("The specified author does not exist.");
        }

        return Ok(post);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _postService.DeletePostAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}