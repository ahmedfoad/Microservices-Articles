using Articles.Abstractions.Constants;
using Blocks.Security;
using Microsoft.AspNetCore.Mvc;
using Submission.Application.UploadFile.UploadManuscriptFile;

namespace Submission.API.Endpoints;

public static class UploadManuscriptFileEndpoint
{
    public static void Map(this IEndpointRouteBuilder app)
    {
        app.MapPost("api/articles/{articleid:int}/assets/manuscript:upload",
            async ([FromRoute] int articleId,
            [FromForm]
            UploadManuscriptFileCommand command,
            ISender sender) =>
            {
                var response = await sender.Send(command with { ArticleId = articleId });
                return Results.Ok(response);
            })
        .RequirRoleAuthorization(Role.CORAUT)
        .WithName("UploadManuscript")
        .WithTags("Assets")
        .Produces<IdResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .DisableAntiforgery(); // because of IFormFile

    }
}