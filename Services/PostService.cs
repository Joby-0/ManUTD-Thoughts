using Models.DTOs;

namespace Services;

public class PostService : IPostService
{
    public Task<PostResponse> CreatePostAsync(PostRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<PostResponse> GetPostByIdAsync(Guid postId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<PostResponse>> GetAllPostsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<PostResponse> UpdatePostAsync(Guid postId, PostRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeletePostAsync(Guid postId)
    {
        throw new NotImplementedException();
    }
}