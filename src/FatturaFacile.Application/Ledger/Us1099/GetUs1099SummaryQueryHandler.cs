// <copyright file="GetUs1099SummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="GetUs1099SummaryQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="summaries">The summary service.</param>
public sealed class GetUs1099SummaryQueryHandler(LedgerAccountingAccess access, Us1099SummaryService summaries)
    : IRequestHandler<GetUs1099SummaryQuery, Us1099SummaryDto>
{
    /// <inheritdoc/>
    public Task<Us1099SummaryDto> Handle(GetUs1099SummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Us1099SummaryDto> HandleCoreAsync(GetUs1099SummaryQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await summaries.SummarizeAsync(request.Year.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
    }
}
