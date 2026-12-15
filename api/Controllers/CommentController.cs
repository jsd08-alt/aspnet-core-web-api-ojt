
using api.Interface;
using api.Model;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comments")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepository;

        public CommentController(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<List<Commit>>> GetAll()
        {
            var comments = await _commentRepository.GetAllAsync();

            return Ok(comments);
        }
    }
}
