// <copyright file="CreditOverridePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The fields of the request body that overrides the credit block of a customer.
/// </summary>
public sealed class CreditOverridePayload
{
    private readonly JsonFieldReader _reader;
    private readonly GrantCreditOverrideCommand _template;

    private CreditOverridePayload(JsonFieldReader reader, GrantCreditOverrideCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypes"/>.</returns>
    public static CreditOverridePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new GrantCreditOverrideCommand(Guid.Empty)
        {
            Scope = reader.ReadString(body, "scope"),
            Reason = reader.ReadString(body, "reason"),
            ExpiresAt = reader.ReadDate(body, "expires_at"),
        };
        return new CreditOverridePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public GrantCreditOverrideCommand EnsureTypes(Guid customerId, IValidator<GrantCreditOverrideCommand> validator) =>
        _reader.EnsureTypes(_template with { CustomerId = customerId }, validator);
}
