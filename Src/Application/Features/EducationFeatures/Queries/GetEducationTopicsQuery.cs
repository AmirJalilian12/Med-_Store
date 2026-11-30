using Application.Contracts;
using Application.Contracts.Specification;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Application.Wrappers;
using Domain.Entities.Education;
using MediatR;

namespace Application.Features.EducationFeatures.Queries;

public sealed class GetEducationTopicsQuery : RequestParameterBasic, IRequest<PaginationResponse<EducationTopicDto>> { }

public sealed class GetEducationTopicsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetEducationTopicsQuery, PaginationResponse<EducationTopicDto>>
{
    public async Task<PaginationResponse<EducationTopicDto>> Handle(GetEducationTopicsQuery request, CancellationToken ct)
    {
        var search = request.Search?.Trim();
        var repository = unitOfWork.Repository<EducationTopic>();
        var count = await repository.CountAnySpec(new TopicSpec(search, request, null), ct);
        var offset = (long)(request.PageIndex - 1) * request.PageSize;
        var topics = offset < count ? await repository.ListAsyncSpec(new TopicSpec(search, request, (int)offset), ct) : [];
        return new(request.PageIndex, request.PageSize, count,
            topics.Select(x => new EducationTopicDto(x.Id, x.Slug, x.Title, x.Description)).ToArray());
    }

    private sealed class TopicSpec : BaseSpecification<EducationTopic>
    {
        public TopicSpec(string? search, GetEducationTopicsQuery request, int? offset)
            : base(x => !x.IsDelete && (string.IsNullOrEmpty(search) || x.Title.ToLower().Contains(search)))
        {
            IsPaginationEnabled = offset.HasValue;
            if (offset is not { } skip) return;
            if (request.TypeSort == TypeSort.Asc) AddOrderBy(x => x.Id);
            else AddOrderByDesc(x => x.Id);
            ApplyPaging(skip, request.PageSize);
        }
    }
}
