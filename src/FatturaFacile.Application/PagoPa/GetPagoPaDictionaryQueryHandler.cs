// <copyright file="GetPagoPaDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="GetPagoPaDictionaryQuery"/>.</summary>
/// <param name="companies">The companies.</param>
public sealed class GetPagoPaDictionaryQueryHandler(IRepository<Company> companies)
    : IRequestHandler<GetPagoPaDictionaryQuery, PagoPaDictionaryDto>
{
    /// <inheritdoc/>
    public Task<PagoPaDictionaryDto> Handle(GetPagoPaDictionaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PagoPaDictionaryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var active = await companies.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        return new PagoPaDictionaryDto
        {
            AuxDigits = PagoPaAuxDigits.All,
            GpdStatuses = GpdSyncStatuses.All,
            PaymentStatuses = PagoPaPaymentStatuses.All,
            FdrStatuses = FdrStatuses.All,
            InstallmentStatuses = PagoPaInstallmentStatuses.All,
            Transports = PagoPaTransports.All,
            Providers = PagoPaProviders.All,
            SplitKinds = PagoPaSplitKinds.All,
            Companies = [.. active.OrderBy(c => c.Code, StringComparer.Ordinal).Select(c => new EbillHubCompanyDto(c.Id, c.Code, c.LegalName))],
        };
    }
}
