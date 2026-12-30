// <copyright file="ListReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Receipts;

/// <summary>Handles <see cref="ListReceiptsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="grid">The grid.</param>
public sealed class ListReceiptsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReceipt> receipts,
    IGridQuery grid)
    : IRequestHandler<ListReceiptsQuery, GridResult<ReceiptDto>>
{
    private static readonly GridColumnMap<AssociationReceipt> Columns = new GridColumnMap<AssociationReceipt>()
        .Add("number", x => x.Number)
        .Add("fiscal_year", x => x.FiscalYear)
        .Add("kind", x => x.Kind)
        .Add("member_id", x => x.MemberId)
        .Add("issued_on", x => x.IssuedOn)
        .Add("amount", x => x.Amount)
        .Add("description", x => x.Description);

    /// <inheritdoc/>
    public Task<GridResult<ReceiptDto>> Handle(ListReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ReceiptDto>> HandleCoreAsync(ListReceiptsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var source = receipts.Query();
        if (request.MemberId is { } memberId)
        {
            source = source.Where(r => r.MemberId == memberId);
        }

        if (request.FiscalYear is { } year)
        {
            source = source.Where(r => r.FiscalYear == year);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(r => r.FiscalYear).ThenByDescending(r => r.SequentialNumber),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(r => new ReceiptDto(
            r.Id,
            r.Number,
            r.FiscalYear,
            r.SequentialNumber,
            r.Kind,
            r.MemberId,
            r.IssuedOn,
            r.Amount,
            r.Description,
            r.CancelledAt is { } at ? DateTime.SpecifyKind(at, DateTimeKind.Utc) : null,
            r.CancellationReason));
    }
}
