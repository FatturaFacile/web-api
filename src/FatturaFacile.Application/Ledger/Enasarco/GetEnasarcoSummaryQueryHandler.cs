// <copyright file="GetEnasarcoSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Handles <see cref="GetEnasarcoSummaryQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="statements">The statement repository.</param>
public sealed class GetEnasarcoSummaryQueryHandler(LedgerAccountingAccess access, IRepository<EnasarcoPrincipalStatement> statements)
    : IRequestHandler<GetEnasarcoSummaryQuery, EnasarcoSummaryDto>
{
    /// <inheritdoc/>
    public Task<EnasarcoSummaryDto> Handle(GetEnasarcoSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnasarcoSummaryDto> HandleCoreAsync(GetEnasarcoSummaryQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year.GetValueOrDefault();
        var rows = request.Quarter is { } quarter
            ? await statements.ListAsync(s => s.Year == year && s.Quarter == quarter, cancellationToken).ConfigureAwait(false)
            : await statements.ListAsync(s => s.Year == year, cancellationToken).ConfigureAwait(false);
        return EnasarcoSummaryDto.From(year, request.Quarter, rows);
    }
}
