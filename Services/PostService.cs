using Models.DTOs;
using DbContext;
using DbModels;
using Microsoft.EntityFrameworkCore;
using DbRepos;

namespace Services;

public class PostService : IPostService
{
    private readonly PostRepo _repo;
    public PostService(MainDbContext dbContext, PostRepo repo)
    {
        _repo = repo;
    }

    public async Task<PostResponse> CreatePostAsync(PostRequest request)
    {
        var post = new PostDbModel
        {
            Title = request.Title,
            Content = request.Content,
            AuthorId = request.AuthorId,
            CreatedAt = DateTime.UtcNow
        };
        await _repo.CreatePostAsync(post);
        return Map(post);
    }

    public async Task<PostResponse?> GetPostByIdAsync(int postId)
    {
        var post = await _repo.GetPostByIdAsync(postId);
        return post is null ? null : Map(post);
    }

    public async Task<IEnumerable<PostResponse>> GetAllPostsAsync()
    {
        var posts = await _repo.GetAllPostsAsync();

        return posts.Select(Map);
    }

    public async Task<PostResponse?> UpdatePostAsync(int postId, PostRequest request)
    {
        var post = await _repo.GetPostByIdAsync(postId);
        if (post is null)
        {
            return null;
        }

        // var authorExists = await _repo.AuthorExistsAsync(request.AuthorId);
        // if (!authorExists)
        // {
        //     return new PostResponse { Success = false };
        // }

        post.Title = request.Title;
        post.Content = request.Content;
        post.AuthorId = request.AuthorId;
        await _repo.UpdatePostAsync(post);
        return Map(post);
    }

    public async Task<bool> DeletePostAsync(int postId)
    {
        var post = await _repo.GetPostByIdAsync(postId);
        if (post is null)
        {
            return false;
        }

        await _repo.DeletePostAsync(postId);
        return true;
    }

    private static PostResponse Map(PostDbModel post)
    {
        return new PostResponse
        {
            Success = true,
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            CreatedAt = post.CreatedAt,
            AuthorId = post.AuthorId
        };
    }
}