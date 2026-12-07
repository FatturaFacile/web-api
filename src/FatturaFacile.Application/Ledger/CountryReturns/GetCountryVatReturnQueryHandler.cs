// <copyright file="GetCountryVatReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Handles <see cref="GetCountryVatReturnQuery"/>.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="returns">The national return service.</param>
public sealed class GetCountryVatReturnQueryHandler(LedgerAccountingAccess access, CountryVatReturnService returns)
    : IRequestHandler<GetCountryVatReturnQuery, CountryVatReturnDto>
{
    /// <inheritdoc/>
    public Task<CountryVatReturnDto> Handle(GetCountryVatReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CountryVatReturnDto> HandleCoreAsync(GetCountryVatReturnQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await returns.BuildAsync(request.Form, request.From.GetValueOrDefault(), request.To.GetValueOrDefault(), request.Credit.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
    }
}
