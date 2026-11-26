using Models.DTOs;

namespace Services;

public interface IPostService
{
    Task<PostResponse> CreatePostAsync(PostRequest request);
    Task<PostResponse> GetPostByIdAsync(Guid postId);
    Task<IEnumerable<PostResponse>> GetAllPostsAsync();
    Task<PostResponse> UpdatePostAsync(Guid postId, PostRequest request);
    Task<bool> DeletePostAsync(Guid postId);
}