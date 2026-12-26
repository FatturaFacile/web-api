// <copyright file="SaveOaiSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Saves the connection settings. A member left out keeps the stored value, as does an empty token.</summary>
public sealed record SaveOaiSettingsCommand : IRequest<OaiSettingDto>
{
    /// <summary>Gets whether the integration is enabled.</summary>
    public bool? IsEnabled { get; init; }

    /// <summary>Gets the environment.</summary>
    public string? Environment { get; init; }

    /// <summary>Gets the bearer token in clear.</summary>
    public string? ApiToken { get; init; }

    /// <summary>Gets the timeout in seconds.</summary>
    public int? TimeoutSeconds { get; init; }

    /// <summary>Gets whether invoices are synchronised periodically.</summary>
    public bool? AutoSyncInvoices { get; init; }

    /// <summary>Gets the enabled countries.</summary>
    public IReadOnlyList<string>? EnabledCountries { get; init; }

    /// <summary>Gets the address under which the API was reached.</summary>
    public string RequestBaseUrl { get; init; } = string.Empty;

    /// <summary>Describes the command without the token.</summary>
    /// <returns>The description.</returns>
    public override string ToString() => nameof(SaveOaiSettingsCommand);
}
