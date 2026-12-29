// <copyright file="GetToolSenderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>Handles <see cref="GetToolSenderQuery"/>.</summary>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The company of the request.</param>
public sealed class GetToolSenderQueryHandler(IRepository<Tenant> tenants, ITenantProvider tenant)
    : IRequestHandler<GetToolSenderQuery, ToolSenderDto>
{
    /// <inheritdoc/>
    public Task<ToolSenderDto> Handle(GetToolSenderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static string Text(JsonElement company, string name) =>
        company.ValueKind == JsonValueKind.Object && company.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()!.Trim()
            : string.Empty;

    private async Task<ToolSenderDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = tenant.TenantId ?? Guid.Empty;
        var company = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), id);
        var settings = company.Preferences().TryGetValue("company", out var stored) ? stored : default;

        // A complete address can also come from the two combined lines of the older company settings.
        var address = SwissCreditorAddresses.From(company);
        var country = address?.Country ?? Text(settings, "country");
        return new ToolSenderDto(
            string.IsNullOrWhiteSpace(company.LegalName) ? company.Name : company.LegalName,
            address?.Street ?? Text(settings, "street"),
            address?.HouseNumber ?? Text(settings, "house_number"),
            address?.PostalCode ?? Text(settings, "postal_code"),
            address?.Town ?? Text(settings, "city"),
            (country.Length == 2 ? country : company.Country).ToUpperInvariant(),
            company.VatNumber ?? string.Empty,
            company.QrIban ?? company.Iban ?? string.Empty);
    }
}
