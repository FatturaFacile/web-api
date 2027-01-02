// <copyright file="GetWithholdingParametersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>
/// Handles <see cref="GetWithholdingParametersQuery"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="translator">Translates the descriptive values.</param>
public sealed class GetWithholdingParametersQueryHandler(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ITranslator translator) : IRequestHandler<GetWithholdingParametersQuery, IReadOnlyDictionary<string, string>>
{
    private const string Prefix = "hr.withholding.";

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> Handle(GetWithholdingParametersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        var country = tenant.Country.ToUpperInvariant();
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        switch (country)
        {
            case "CH":
                values["canton"] = "TI";
                await AddAsync(values, "agreement", "New IT-CH Cross-border Agreement 2024", cancellationToken).ConfigureAwait(false);
                await AddAsync(values, "swiss_withholding_limit", "80% cantonal tax rate applied at source in Switzerland", cancellationToken).ConfigureAwait(false);
                await AddAsync(values, "italian_tax_credit", "Applicable up to CHF 10,000 threshold with Italian IRPEF offsetting", cancellationToken).ConfigureAwait(false);
                break;
            case "IT":
                values["country"] = country;
                await AddAsync(values, "inps_contributions", "Standard IVS 9.19% employee, 23.81% employer", cancellationToken).ConfigureAwait(false);
                await AddAsync(values, "inail_rate", "Risk class tariff table", cancellationToken).ConfigureAwait(false);
                break;
            default:
                values["country"] = country;
                await AddAsync(values, "note", "No cross-border withholding parameters are configured for this country.", cancellationToken).ConfigureAwait(false);
                break;
        }

        return values;
    }

    private async Task AddAsync(Dictionary<string, string> values, string name, string fallback, CancellationToken cancellationToken) =>
        values[name] = await translator.TranslateAsync(Prefix + name, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;
}
