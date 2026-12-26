// <copyright file="OaiAnnuaire.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The common steps of the Annuaire endpoints.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
public sealed class OaiAnnuaire(OaiStore store, OaiGatewayClient gateway)
{
    private const string Mandate = "proof_of_authority";

    /// <summary>Copies an answer without the signed mandate, which is never stored.</summary>
    /// <param name="answer">The answer.</param>
    /// <returns>The copy.</returns>
    public static JsonObject Clean(JsonObject answer)
    {
        ArgumentNullException.ThrowIfNull(answer);
        var copy = (JsonObject)answer.DeepClone();
        _ = copy.Remove(Mandate);
        return copy;
    }

    /// <summary>Reads stored JSON as an element.</summary>
    /// <param name="json">The JSON, or nothing.</param>
    /// <returns>The element, an empty object when nothing is stored.</returns>
    public static JsonElement Element(string? json)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
        return document.RootElement.Clone();
    }

    /// <summary>Gets a French configuration of the company and the target of its calls.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked configuration and the target.</returns>
    /// <exception cref="OaiException">The company is not French.</exception>
    public async Task<(OaiCompanyConfiguration Row, OaiGatewayTarget Target)> OpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(row.Country, OaiCountries.France, StringComparison.Ordinal))
        {
            throw OaiErrors.FrenchOnly();
        }

        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        return (row, gateway.Open(setting));
    }
}
