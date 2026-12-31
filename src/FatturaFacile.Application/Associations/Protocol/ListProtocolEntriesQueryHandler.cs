// <copyright file="ListProtocolEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Handles <see cref="ListProtocolEntriesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="entries">The protocol entries.</param>
/// <param name="grid">The grid.</param>
/// <param name="protector">The field protection.</param>
public sealed class ListProtocolEntriesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProtocolEntry> entries,
    IGridQuery grid,
    ISecretProtector protector)
    : IRequestHandler<ListProtocolEntriesQuery, GridResult<ProtocolEntryDto>>
{
    private static readonly GridColumnMap<AssociationProtocolEntry> Columns = new GridColumnMap<AssociationProtocolEntry>()
        .Add("number", x => x.Number)
        .Add("fiscal_year", x => x.FiscalYear)
        .Add("direction", x => x.Direction)
        .Add("registered_on", x => x.RegisteredOn)
        .Add("subject", x => x.Subject)
        .Add("category", x => x.Category);

    /// <inheritdoc/>
    public Task<GridResult<ProtocolEntryDto>> Handle(ListProtocolEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProtocolEntryDto>> HandleCoreAsync(ListProtocolEntriesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var source = entries.Query();
        if (request.Year is { } year and >= 1900 and <= 2200)
        {
            source = source.Where(e => e.FiscalYear == year);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(e => e.FiscalYear).ThenByDescending(e => e.SequentialNumber),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(e => ProtocolEntryMapping.ToDto(e, protector));
    }
}
