using api.Interface;
using api.Mappers;
using api.Dtos.Comment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using api.Model;
using api.Extensions;

namespace api.Controllers
{
    [Route("api/comments")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IStockRepository _stockRepository;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(
            ICommentRepository commentRepository,
            IStockRepository stockRepository, UserManager<AppUser> userManager)
        {
            _commentRepository = commentRepository;
            _stockRepository = stockRepository;
            _userManager = userManager;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetAll()
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            

            var comments = await _commentRepository.GetAllAsync();

            var commentDtos = comments
                .Select(comment => comment.ToCommentDto())
                .ToList();

            return Ok(commentDtos);
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CommentDto>> GetById(int id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = await _commentRepository.GetByIdAsync(id);

            if (comment == null)
            {
                return NotFound();
            }

            return Ok(comment.ToCommentDto());
        }

        // CREATE COMMENT FOR A STOCK
        [HttpPost("{stockId:int}")]
        public async Task<IActionResult> Create(
            [FromRoute] int stockId,
            [FromBody] CreateCommentDto commentDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _stockRepository.StockExistsAsync(stockId))
            {
                return BadRequest($"Stock with ID {stockId} not found.");
            }

            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);

            var commentModel = commentDto.ToCommentFromCreate(stockId);
            commentModel.AppUserId = appUser.Id;
            await _commentRepository.CreateAsync(commentModel);

            return CreatedAtAction(
                nameof(GetById),
                new { id = commentModel.Id },
                commentModel.ToCommentDto()
            );
        }

        // UPDATE COMMENT
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateCommentRequestDto updateDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var commentModel = updateDto.ToCommentFromUpdate();

            var updatedComment = await _commentRepository.UpdateAsync(
                id,
                commentModel
            );

            if (updatedComment == null)
            {
                return NotFound($"Comment with ID {id} not found.");
            }

            return Ok(updatedComment.ToCommentDto());
        }

       [HttpDelete]
       [Route("{id:int}")]

        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

             var commentModel = await _commentRepository.DeleteAsync(id);  

               if (commentModel == null)
               {
                    return NotFound("Comment not found.");
               }

               return Ok(commentModel.ToCommentDto());
        }
    }
}