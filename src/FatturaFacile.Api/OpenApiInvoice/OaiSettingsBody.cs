// <copyright file="OaiSettingsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of the settings update.</summary>
/// <param name="IsEnabled">Whether the integration is enabled.</param>
/// <param name="Environment">The environment.</param>
/// <param name="ApiToken">The token; empty keeps the stored one.</param>
/// <param name="TimeoutSeconds">The timeout.</param>
/// <param name="AutoSyncInvoices">Whether invoices are synchronised.</param>
/// <param name="EnabledCountries">The enabled countries.</param>
public sealed record OaiSettingsBody(bool? IsEnabled, string? Environment, string? ApiToken, int? TimeoutSeconds, bool? AutoSyncInvoices, IReadOnlyList<string>? EnabledCountries);
