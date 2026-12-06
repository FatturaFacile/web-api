// <copyright file="CreditOverrideRevokePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The fields of the request body that revokes a credit override.
/// </summary>
public sealed class CreditOverrideRevokePayload
{
    private readonly JsonFieldReader _reader;
    private readonly RevokeCreditOverrideCommand _template;

    private CreditOverrideRevokePayload(JsonFieldReader reader, RevokeCreditOverrideCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypes"/>.</returns>
    public static CreditOverrideRevokePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new RevokeCreditOverrideCommand(Guid.Empty)
        {
            Reason = reader.ReadString(body, "reason"),
        };
        return new CreditOverrideRevokePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <param name="id">The override to revoke.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public RevokeCreditOverrideCommand EnsureTypes(Guid id, IValidator<RevokeCreditOverrideCommand> validator) =>
        _reader.EnsureTypes(_template with { Id = id }, validator);
}
