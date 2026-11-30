using Application.Contracts;
using Application.Wrappers;
using Domain.Entities.BaseEntities;
using Domain.Entities.PatientCare;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Clinical;

internal static class ClinicalFeatureSupport
{
    public static IQueryable<T> Active<T>(this IUnitOfWork unitOfWork) where T : BaseEntity =>
        unitOfWork.Context.Set<T>().AsNoTracking().Where(x => !x.IsDelete);

    public static async Task<PaginationResponse<T>> ToClinicalPage<T>(this IQueryable<T> orderedQuery,
        PaginationParametersDto request, CancellationToken ct) where T : class
    {
        var count = await orderedQuery.CountAsync(ct);
        var skip = (long)(request.PageIndex - 1) * request.PageSize;
        var items = skip < count ? await orderedQuery.Skip((int)skip).Take(request.PageSize).ToListAsync(ct) : [];
        return new(request.PageIndex, request.PageSize, count, items);
    }

    public static Task<int> RequireClinicianId(this IUnitOfWork unitOfWork, string actor, CancellationToken ct) =>
        RequireLinkedId(unitOfWork.Active<Clinician>().Where(x => x.AccountId == actor).Select(x => x.Id), actor, ct);

    public static Task<int> RequirePatientId(this IUnitOfWork unitOfWork, string actor, CancellationToken ct) =>
        RequireLinkedId(unitOfWork.Active<Patient>().Where(x => x.AccountId == actor).Select(x => x.Id), actor, ct);

    private static async Task<int> RequireLinkedId(IQueryable<int> query, string actor, CancellationToken ct)
    {
        if (!ClinicalAccountId.IsValid(actor))
            throw new NotFoundException("حساب متصل پیدا نشد.");
        var id = await query.SingleOrDefaultAsync(ct);
        return id > 0 ? id : throw new NotFoundException("حساب متصل پیدا نشد.");
    }

    public static void Audit(this IUnitOfWork unitOfWork, int recordId, string actor, RecordAccessAction action) =>
        unitOfWork.Context.Set<MedicalRecordAccessEvent>().Add(new()
        {
            MedicalRecordId = recordId, ActorAccountId = actor, Action = action,
            OccurredAt = DateTimeOffset.UtcNow, AccessGranted = true
        });

    public static string Required(string? value, int maximum, string field)
    {
        var normalized = value?.Trim();
        return !string.IsNullOrWhiteSpace(normalized) && normalized.Length <= maximum
            ? normalized : throw new BadRequestException($"{field} باید بین ۱ تا {maximum} نویسه باشد.");
    }

    public static string? Optional(string? value, int maximum, string field) =>
        string.IsNullOrWhiteSpace(value) ? null : Required(value, maximum, field);
}
