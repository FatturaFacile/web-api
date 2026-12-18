// <copyright file="PublishShiftsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>
/// Handles <see cref="PublishShiftsCommand"/>. A plan that breaks the working time rules is published only when the planner
/// confirms it with a reason, for example a permit of the authority: the reason and the findings stay on the publication.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="publications">The publications.</param>
/// <param name="checker">The working time rules checker.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class PublishShiftsCommandHandler(
    TimeActors actors,
    IRepository<Shift> shifts,
    IRepository<ShiftPublication> publications,
    ShiftRuleChecker checker,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<PublishShiftsCommand, ShiftPublicationDto>
{
    /// <inheritdoc/>
    public Task<ShiftPublicationDto> Handle(PublishShiftsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftPublicationDto> HandleCoreAsync(PublishShiftsCommand request, CancellationToken cancellationToken)
    {
        var (from, to) = (request.From.Value!.Value, request.To.Value!.Value);
        var departmentId = request.DepartmentId.Or(fallback: null);
        var reason = request.AcknowledgementReason.Or(fallback: null);
        var violations = await checker.CheckAsync(from, to, departmentId, cancellationToken).ConfigureAwait(false);
        var blocking = violations.Count(x => x.IsBlocking);
        if (blocking > 0 && reason is null)
        {
            throw ShiftErrors.PublicationBlocked(blocking);
        }

        var inPeriod = await shifts.ListAsync(x => x.WorkDate >= from && x.WorkDate <= to && x.Status == ShiftStatuses.Draft, cancellationToken).ConfigureAwait(false);
        var drafts = inPeriod.Where(x => departmentId is null || x.DepartmentId == departmentId).ToList();
        var publication = new ShiftPublication
        {
            PeriodFrom = from,
            PeriodTo = to,
            DepartmentId = departmentId,
            ShiftCount = drafts.Count,
            EmployeeCount = drafts.Select(x => x.EmployeeId).Distinct().Count(),
            Violations = ShiftViolationJson.Write(violations),
            AcknowledgementReason = reason,
            PublishedBy = actors.RequireUserId(),
            PublishedAt = clock.GetUtcNow().UtcDateTime,
        };
        await publications.AddAsync(publication, cancellationToken).ConfigureAwait(false);
        foreach (var shift in drafts)
        {
            shift.Status = ShiftStatuses.Published;
            shift.ShiftPublicationId = publication.Id;
            shifts.Update(shift);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.PublicationOf(publication);
    }
}
