using System.ComponentModel.DataAnnotations;
using Application.Contracts;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Application.Wrappers;
using Domain.Entities.Education;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.EducationFeatures.Queries;

public sealed class GetEducationArticlesQuery : RequestParameterBasic, IRequest<PaginationResponse<EducationArticleDto>>
{
    [StringLength(16)]
    public string LanguageCode { get; set; } = "fa";
    public int? TopicId { get; set; }
    public EducationKind? Kind { get; set; }
}

public sealed record GetEducationArticleQuery(string LanguageCode, string Slug) : IRequest<EducationDetailDto>;

public sealed class GetEducationArticlesQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetEducationArticlesQuery, PaginationResponse<EducationArticleDto>>
{
    public Task<PaginationResponse<EducationArticleDto>> Handle(GetEducationArticlesQuery request, CancellationToken ct)
    {
        var language = (request.LanguageCode ?? "fa").Trim().ToLowerInvariant();
        var search = request.Search?.Trim();
        var query = from entry in PublishedEducation.Query(unitOfWork, language)
                    where (request.TopicId == null || entry.Article.TopicId == request.TopicId)
                        && (request.Kind == null || entry.Article.Kind == request.Kind)
                        && (string.IsNullOrEmpty(search) || entry.Revision.Title.ToLower().Contains(search))
                    select entry;
        var ordered = request.TypeSort == TypeSort.Asc
            ? query.OrderBy(x => x.Revision.PublishedAt).ThenBy(x => x.Article.Id)
            : query.OrderByDescending(x => x.Revision.PublishedAt).ThenByDescending(x => x.Article.Id);
        return ordered.Select(x => new EducationArticleDto(x.Article.Id, x.Article.Slug, x.Article.LanguageCode,
            x.Article.Kind, x.Revision.Title, x.Revision.Summary, x.Revision.PublishedAt!.Value)).ToClinicalPage(request, ct);
    }
}

public sealed class GetEducationArticleQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetEducationArticleQuery, EducationDetailDto>
{
    public async Task<EducationDetailDto> Handle(GetEducationArticleQuery request, CancellationToken ct)
    {
        var language = request.LanguageCode.Trim().ToLowerInvariant();
        var slug = request.Slug.Trim().ToLowerInvariant();
        var activeMedia = unitOfWork.Active<EducationalMedia>();
        return await PublishedEducation.Query(unitOfWork, language)
            .Where(x => x.Article.Slug == slug)
            .Select(x => new EducationDetailDto(
                new EducationArticleDto(x.Article.Id, x.Article.Slug, x.Article.LanguageCode, x.Article.Kind,
                    x.Revision.Title, x.Revision.Summary, x.Revision.PublishedAt!.Value),
                x.Revision.Blocks.Where(b => !b.IsDelete).OrderBy(b => b.DisplayOrder).Select(b =>
                    new EducationBlockDto(b.DisplayOrder, b.Heading, b.Text,
                        activeMedia.Any(m => m.Id == b.EducationalMediaId) ? b.EducationalMediaId : null,
                        b.Caption, b.AltText, b.VideoTranscript)).ToList(),
                x.Revision.Sources.Where(s => !s.IsDelete).OrderBy(s => s.Id).Select(s =>
                    new EducationSourceDto(s.Title, s.Publisher, s.Url, s.PublishedOn)).ToList()))
            .SingleOrDefaultAsync(ct) ?? throw new NotFoundException("مطلب منتشرشده پیدا نشد.");
    }
}

internal static class PublishedEducation
{
    internal sealed class PublishedRevision
    {
        public required EducationalArticle Article { get; init; }
        public required EducationalArticleRevision Revision { get; init; }
    }

    public static IQueryable<PublishedRevision> Query(IUnitOfWork unitOfWork, string language)
    {
        var now = DateTimeOffset.UtcNow;
        return from article in unitOfWork.Active<EducationalArticle>()
               join topic in unitOfWork.Active<EducationTopic>() on article.TopicId equals topic.Id
               join revision in unitOfWork.Active<EducationalArticleRevision>()
                   on new { ArticleId = article.Id, RevisionId = article.PublishedRevisionId }
                   equals new { revision.ArticleId, RevisionId = (int?)revision.Id }
               where article.LanguageCode == language && article.ArchivedAt == null
                   && revision.ReviewStatus == EducationReviewStatus.Approved
                   && revision.ReviewedAt != null && revision.PublishedAt != null && revision.PublishedAt <= now
               select new PublishedRevision { Article = article, Revision = revision };
    }
}
