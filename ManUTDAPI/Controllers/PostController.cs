namespace Controllers;

using Microsoft.AspNetCore.Mvc;
using Services;
using Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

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

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<PostResponse>> Create([FromBody] PostRequest request)
    {
        var requestUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (requestUserId is null || requestUserId != request.AuthorId.ToString())
        {
            return Forbid();
        }
        if (User.IsInRole("User") && request.AuthorId != int.Parse(requestUserId))
        {
            return Forbid();
        }


        var post = await _postService.CreatePostAsync(request);
        if (!post.Success)
        {
            return BadRequest("The specified author does not exist.");
        }

        return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
    }

    [Authorize(Roles = "Admin, User")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<PostResponse>> Update(int id, [FromBody] PostRequest request)
    {
        var requestUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (requestUserId is null || requestUserId != request.AuthorId.ToString())
        {
            return Forbid();
        }
        if (User.IsInRole("User") && request.AuthorId != int.Parse(requestUserId))
        {
            return Forbid();
        }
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
    [Authorize(Roles = "Admin, User")]
    public async Task<IActionResult> Delete(int id)
    {
        var requestUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (requestUserId is null)
        {
            return Forbid();
        }

        var deleted = await _postService.DeletePostAsync(id);
        return deleted ? NoContent() : NotFound();
    }

}