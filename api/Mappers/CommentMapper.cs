
using api.Model;
using api.Dtos.Comment;

namespace api.Mappers
{
    public static class CommentMappers
    {
        // MODEL TO DTO
        public static CommentDto ToCommentDto(this Comment commentModel)
        {
            return new CommentDto
            {
                Id = commentModel.Id,
                Title = commentModel.Title,
                Content = commentModel.Content,
                CreatedOn = commentModel.CreatedOn,
                CreatedBy = commentModel.AppUser?.UserName ?? string.Empty,
                StockId = commentModel.StockId
            };
        }

        // CREATE DTO TO MODEL
        public static Comment ToCommentFromCreate(
            this CreateCommentDto commentDto,
            int stockId)
        {
            return new Comment
            {
                Title = commentDto.Title,
                Content = commentDto.Content,
                CreatedOn = DateTime.UtcNow,
                StockId = stockId
            };
        }

        // UPDATE DTO TO MODEL
        public static Comment ToCommentFromUpdate(
            this UpdateCommentRequestDto commentDto)
        {
            return new Comment
            {
                Title = commentDto.Title,
                Content = commentDto.Content
            };
        }
    }
}
