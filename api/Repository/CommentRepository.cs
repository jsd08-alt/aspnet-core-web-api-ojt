using api.Data;
using api.Interface;
using api.Model;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<Comment>> GetAllAsync()
        {
            return await _context.Comments.ToListAsync();
        }

        // GET BY ID
        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments.FindAsync(id);
        }

        // CREATE
        public async Task<Comment> CreateAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();

            return comment;
        }

        // UPDATE
        public async Task<Comment?> UpdateAsync(
            int id,
            Comment commentModel)
        {
            var existingComment = await _context.Comments.FindAsync(id);

            if (existingComment == null)
            {
                return null;
            }

            existingComment.Title = commentModel.Title;
            existingComment.Content = commentModel.Content;

            await _context.SaveChangesAsync();

            return existingComment;
        }

          public async Task<Comment?> DeleteAsync(int id)
          {
               var commentModel = await _context.Comments.FirstOrDefaultAsync(x => x.Id == id);
               if (commentModel != null)
               {
                    _context.Comments.Remove(commentModel);
                    await _context.SaveChangesAsync();
               }
               return commentModel;
          }
     }
}