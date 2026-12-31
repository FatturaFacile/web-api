// <copyright file="ListFeeInstalmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeInstalments;

/// <summary>Handles <see cref="ListFeeInstalmentsQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="assignments">The fees.</param>
/// <param name="grid">The grid.</param>
public sealed class ListFeeInstalmentsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationFeeAssignment> assignments,
    IGridQuery grid)
    : IRequestHandler<ListFeeInstalmentsQuery, GridResult<FeeInstalmentListItemDto>>
{
    private static readonly GridColumnMap<AssociationFeeInstalment> Columns = new GridColumnMap<AssociationFeeInstalment>()
        .Add("due_on", x => x.DueOn)
        .Add("amount", x => x.Amount)
        .Add("paid_amount", x => x.PaidAmount)
        .Add("status", x => x.Status)
        .Add("sequence", x => x.Sequence);

    /// <inheritdoc/>
    public Task<GridResult<FeeInstalmentListItemDto>> Handle(ListFeeInstalmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FeeInstalmentListItemDto>> HandleCoreAsync(ListFeeInstalmentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var source = instalments.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            source = source.Where(i => i.Status == request.Status);
        }

        if (request.DueBefore is { } before)
        {
            source = source.Where(i => i.DueOn <= before);
        }

        if (request.MemberId is { } memberId)
        {
            var fees = assignments.Query();
            source = source.Where(i => fees.Any(a => a.Id == i.FeeAssignmentId && a.MemberId == memberId));
        }

        var result = await grid.ExecuteAsync(
            source.OrderBy(i => i.DueOn).ThenBy(i => i.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);

        var ids = (result.Page?.Items ?? []).Select(i => i.FeeAssignmentId).Distinct().ToList();
        var found = ids.Count == 0 ? [] : await assignments.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var byId = found.ToDictionary(a => a.Id, a => new FeeInstalmentAssignmentDto(a.Id, a.MemberId, a.PayerContactId, a.CourseId, a.Description, a.Status));
        return result.Map(i => new FeeInstalmentListItemDto(i.Id, i.Sequence, i.DueOn, i.Amount, i.PaidAmount, i.Status, byId.GetValueOrDefault(i.FeeAssignmentId)));
    }
}
