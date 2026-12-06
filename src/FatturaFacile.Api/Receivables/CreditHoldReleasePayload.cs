// <copyright file="CreditHoldReleasePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The fields of the request body that releases a credit hold.
/// </summary>
public sealed class CreditHoldReleasePayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReleaseCustomerHoldCommand _template;

    private CreditHoldReleasePayload(JsonFieldReader reader, ReleaseCustomerHoldCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypes"/>.</returns>
    public static CreditHoldReleasePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ReleaseCustomerHoldCommand(Guid.Empty)
        {
            Notes = reader.ReadString(body, "notes"),
        };
        return new CreditHoldReleasePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <param name="holdId">The hold to release.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public ReleaseCustomerHoldCommand EnsureTypes(Guid holdId, IValidator<ReleaseCustomerHoldCommand> validator) =>
        _reader.EnsureTypes(_template with { HoldId = holdId }, validator);
}
