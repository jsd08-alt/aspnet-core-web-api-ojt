
using api.Model;

namespace api.Interface
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetAllAsync();
        Task<Comment> CreateAsync(Comment comment);

        Task<Comment?> GetByIdAsync(int id);

    }
}
