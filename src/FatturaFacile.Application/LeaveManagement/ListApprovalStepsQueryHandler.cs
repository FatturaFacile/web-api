// <copyright file="ListApprovalStepsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListApprovalStepsQuery"/>.</summary>
/// <param name="book">The request book.</param>
/// <param name="steps">The approval steps.</param>
/// <param name="employees">The employees.</param>
/// <param name="actors">The actors.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListApprovalStepsQueryHandler(LmRequestBook book, IRepository<LmRequestApprovalStep> steps, IRepository<Employee> employees, LmActors actors, IMapper mapper)
    : IRequestHandler<ListApprovalStepsQuery, IReadOnlyList<LmApprovalStepDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LmApprovalStepDto>> Handle(ListApprovalStepsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LmApprovalStepDto>> HandleCoreAsync(ListApprovalStepsQuery query, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var found = (await steps.ListAsync(x => x.LeaveRequestId == leave.Id, cancellationToken).ConfigureAwait(false)).OrderBy(x => x.StepOrder).ToList();
        if (!await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            var me = actors.RequireUserId();
            if (!found.Exists(x => x.ApproverUserId == me)
                && !await employees.AnyAsync(x => x.Id == leave.EmployeeId && x.UserId == me, cancellationToken).ConfigureAwait(false))
            {
                throw LmErrors.Forbidden();
            }
        }

        return [.. found.Select(mapper.Map<LmApprovalStepDto>)];
    }
}
