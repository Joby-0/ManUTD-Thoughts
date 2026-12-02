using DbContext;
using DbModels;
using Microsoft.EntityFrameworkCore;

namespace DbRepos;

public class PostRepo 
{
    private readonly MainDbContext _dbContext;

    public PostRepo(MainDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PostDbModel> CreatePostAsync(PostDbModel post)
    {
        _dbContext.Posts.Add(post);
        await _dbContext.SaveChangesAsync();
        return post;
    }

    public async Task<PostDbModel?> GetPostByIdAsync(int postId)
    {
        return await _dbContext.Posts.FindAsync(postId);
    }

    public async Task<IEnumerable<PostDbModel>> GetAllPostsAsync()
    {
        return await _dbContext.Posts
            .AsNoTracking()
            .OrderByDescending(post => post.CreatedAt)
            .ToListAsync();
    }

    public async Task<PostDbModel?> UpdatePostAsync(PostDbModel post)
    {
        var existingPost = await _dbContext.Posts.FindAsync(post.Id);
        if (existingPost is null)
        {
            return null;
        }

        existingPost.Title = post.Title;
        existingPost.Content = post.Content;
        existingPost.AuthorId = post.AuthorId;

        await _dbContext.SaveChangesAsync();
        return existingPost;
    }

    public async Task<bool> DeletePostAsync(int postId)
    {
        var post = await _dbContext.Posts.FindAsync(postId);
        if (post is null)
        {
            return false;
        }

        _dbContext.Posts.Remove(post);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}