// <copyright file="RenewBlanketAgreementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The optional fields of a blanket agreement renewal request body.
/// </summary>
public sealed class RenewBlanketAgreementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RenewBlanketAgreementCommand _template;

    private RenewBlanketAgreementPayload(JsonFieldReader reader, RenewBlanketAgreementCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypes"/>.</returns>
    public static RenewBlanketAgreementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new RenewBlanketAgreementCommand(Guid.Empty)
        {
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return new RenewBlanketAgreementPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <param name="id">The agreement to renew.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public RenewBlanketAgreementCommand EnsureTypes(Guid id, IValidator<RenewBlanketAgreementCommand> validator) =>
        _reader.EnsureTypes(_template with { Id = id }, validator);
}
