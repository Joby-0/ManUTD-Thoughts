using Models.DTOs;

namespace Services;

public interface IPostService
{
    Task<PostResponse> CreatePostAsync(PostRequest request);
    Task<PostResponse?> GetPostByIdAsync(int postId);
    Task<IEnumerable<PostResponse>> GetAllPostsAsync();
    Task<PostResponse?> UpdatePostAsync(int postId, PostRequest request);
    Task<bool> DeletePostAsync(int postId);
}