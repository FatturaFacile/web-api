// <copyright file="GetDeclarationOfIntentSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Handles <see cref="GetDeclarationOfIntentSummaryQuery"/> (Laravel "DeclarationOfIntentService::annualSummary").
/// </summary>
/// <param name="declarations">The declaration repository.</param>
public sealed class GetDeclarationOfIntentSummaryQueryHandler(IRepository<DeclarationOfIntent> declarations)
    : IRequestHandler<GetDeclarationOfIntentSummaryQuery, DeclarationOfIntentSummaryDto>
{
    /// <inheritdoc/>
    public Task<DeclarationOfIntentSummaryDto> Handle(GetDeclarationOfIntentSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(int.Parse(request.Year!, NumberStyles.Integer, CultureInfo.InvariantCulture), cancellationToken);
    }

    private static DeclarationTotalsDto Total(IEnumerable<DeclarationOfIntent> rows, string direction)
    {
        var selected = rows.Where(d => string.Equals(d.Direction, direction, StringComparison.Ordinal)).ToList();
        return new DeclarationTotalsDto(selected.Count, selected.Sum(d => d.PlafondAmount), selected.Sum(d => d.ConsumedAmount));
    }

    private async Task<DeclarationOfIntentSummaryDto> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await declarations.ListAsync(d => d.Year == year, cancellationToken).ConfigureAwait(false);
        return new DeclarationOfIntentSummaryDto(year, Total(rows, DeclarationDirections.Received), Total(rows, DeclarationDirections.Issued));
    }
}
