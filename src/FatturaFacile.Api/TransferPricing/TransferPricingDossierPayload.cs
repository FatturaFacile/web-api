// <copyright file="TransferPricingDossierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Api.TransferPricing;

/// <summary>Reads the bodies of the dossier and year-end requests.</summary>
public static class TransferPricingDossierPayload
{
    /// <summary>Reads the body of <see cref="VerifyDossierCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VerifyDossierCommand> VerifyAsync(Guid id, JsonElement body, IValidator<VerifyDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyDossierCommand(id, reader.ReadString(body, "note").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PreviewYearEndQuery"/>.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewYearEndQuery> PreviewAsync(Guid agreementId, JsonElement body, IValidator<PreviewYearEndQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewYearEndQuery(agreementId, Read(reader, body));
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateYearEndRunCommand"/>.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateYearEndRunCommand> CreateAsync(Guid agreementId, JsonElement body, IValidator<CreateYearEndRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateYearEndRunCommand(agreementId, Read(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static YearEndInput Read(JsonFieldReader reader, JsonElement body) =>
        new(reader.ReadInt(body, "fiscal_year").Value, reader.ReadString(body, "indicator").Value, reader.ReadString(body, "notes").Value);
}
