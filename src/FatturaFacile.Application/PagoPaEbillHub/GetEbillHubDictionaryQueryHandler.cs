// <copyright file="GetEbillHubDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="GetEbillHubDictionaryQuery"/>.</summary>
/// <param name="companies">The companies.</param>
public sealed class GetEbillHubDictionaryQueryHandler(IRepository<Company> companies)
    : IRequestHandler<GetEbillHubDictionaryQuery, EbillHubDictionaryDto>
{
    /// <inheritdoc/>
    public Task<EbillHubDictionaryDto> Handle(GetEbillHubDictionaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<EbillHubDictionaryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var active = await companies.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        return new EbillHubDictionaryDto
        {
            Networks = EbillNetworks.All,
            FallbackChannels = EbillFallbackChannels.All,
            SubscriptionStatuses = EbillSubscriptionStatuses.All,
            TransmissionStatuses = HubTransmissionStatuses.All,
            Providers = EbillProviders.All,
            Companies = [.. active.OrderBy(c => c.Code, StringComparer.Ordinal).Select(c => new EbillHubCompanyDto(c.Id, c.Code, c.LegalName))],
        };
    }
}
