// <copyright file="GetModelo390QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Handles <see cref="GetModelo390Query"/>.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="returns">The national return service.</param>
public sealed class GetModelo390QueryHandler(LedgerAccountingAccess access, CountryVatReturnService returns)
    : IRequestHandler<GetModelo390Query, CountryVatReturnDto>
{
    /// <inheritdoc/>
    public Task<CountryVatReturnDto> Handle(GetModelo390Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CountryVatReturnDto> HandleCoreAsync(GetModelo390Query request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await returns.YearAsync(request.Year.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
    }
}
