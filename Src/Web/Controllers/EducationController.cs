using Application.Dtos.Clinical;
using Application.Features.EducationFeatures.Queries;
using Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Common;

namespace Web.Controllers;

[AllowAnonymous]
public sealed class EducationController : BaseApiController
{
    [HttpGet("topics")]
    public async Task<ActionResult<PaginationResponse<EducationTopicDto>>> GetTopics(
        [FromQuery] GetEducationTopicsQuery request, CancellationToken ct) => Ok(await Mediator.Send(request, ct));

    [HttpGet("articles")]
    public async Task<ActionResult<PaginationResponse<EducationArticleDto>>> GetArticles(
        [FromQuery] GetEducationArticlesQuery request, CancellationToken ct) => Ok(await Mediator.Send(request, ct));

    [HttpGet("articles/{languageCode}/{slug}")]
    public async Task<ActionResult<EducationDetailDto>> GetArticle(string languageCode, string slug, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetEducationArticleQuery(languageCode, slug), ct));
}
