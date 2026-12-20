// <copyright file="ListEbillHubTransmissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="ListEbillHubTransmissionsQuery"/>; only the transmissions that a biller profile sends are listed.</summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="reader">The reader.</param>
public sealed class ListEbillHubTransmissionsQueryHandler(IRepository<EbillTransmission> transmissions, IGridQuery gridQuery, EbillHubTransmissionReader reader)
    : IRequestHandler<ListEbillHubTransmissionsQuery, GridResult<EbillHubTransmissionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EbillHubTransmissionDto>> Handle(ListEbillHubTransmissionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EbillHubTransmissionDto>> HandleCoreAsync(ListEbillHubTransmissionsQuery request, CancellationToken cancellationToken)
    {
        var ordered = transmissions.Query().Where(t => t.BillerProfileId != null).OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id);
        var result = await gridQuery.ExecuteAsync(ordered, EbillHubListings.Transmissions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = result.Page is { } page
            ? await reader.PresentAsync([.. page.Items], withEvents: false, cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, EbillHubTransmissionDto>();
        return result.Map(t => presented[t.Id]);
    }
}
