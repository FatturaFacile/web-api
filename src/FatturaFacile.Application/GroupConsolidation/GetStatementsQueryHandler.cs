// <copyright file="GetStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetStatementsQuery"/>.</summary>
/// <param name="worksheets">The stored results.</param>
public sealed class GetStatementsQueryHandler(GroupWorksheetService worksheets) : IRequestHandler<GetStatementsQuery, StatementsDto>
{
    /// <inheritdoc/>
    public Task<StatementsDto> Handle(GetStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementsDto> HandleCoreAsync(GetStatementsQuery request, CancellationToken cancellationToken)
    {
        var worksheet = await worksheets.LoadAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        return GroupStatementBuilder.Build(worksheet.Cells[GroupWorksheetBalances.Final], worksheet.Opening, worksheet.Natures);
    }
}
