// <copyright file="ItalianVatPlafondPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.Plafond;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the requests of the plafond endpoints.
/// </summary>
public static class ItalianVatPlafondPayloads
{
    /// <summary>Reads the body of a plafond check.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<CheckItalianVatPlafondQuery> ReadCheckAsync(JsonElement body, IValidator<CheckItalianVatPlafondQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CheckItalianVatPlafondQuery(
            reader.ReadGuid(body, "contact_id").Value,
            reader.ReadDateOnly(body, "date").Value,
            reader.ReadDecimal(body, "amount").Value,
            reader.ReadGuid(body, "declaration_id").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a revocation.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The optional JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RevokeItalianVatDeclarationCommand> ReadRevocationAsync(Guid id, JsonElement body, IValidator<RevokeItalianVatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RevokeItalianVatDeclarationCommand(id, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the parameters of an evaluation, from the body and then from the query string.</summary>
    /// <param name="body">The optional JSON body.</param>
    /// <param name="query">The query string.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<EvaluateItalianVatExporterPlafondCommand> ReadEvaluationAsync(
        JsonElement body,
        IQueryCollection query,
        IValidator<EvaluateItalianVatExporterPlafondCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var mode = reader.ReadString(body, "mode").Value;
        var asOf = reader.ReadDateOnly(body, "as_of").Value;
        var fallback = new LedgerQueryReader(query);
        mode ??= fallback.ReadString("mode");
        asOf ??= fallback.ReadDate("as_of");
        fallback.ThrowIfInvalid();
        return reader.EnsureTypesAsync(new EvaluateItalianVatExporterPlafondCommand(mode, asOf), validator, cancellationToken);
    }
}
