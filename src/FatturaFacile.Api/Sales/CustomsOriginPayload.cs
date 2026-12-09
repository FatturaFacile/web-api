// <copyright file="CustomsOriginPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.CrossBorder;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The optional body of a customs origin evaluation.
/// </summary>
public static class CustomsOriginPayload
{
    /// <summary>
    /// Reads the body and rejects values of the wrong type.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="body">The body, possibly empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<EvaluateCustomsOriginCommand> ReadAsync(
        Guid invoiceId,
        JsonElement body,
        IValidator<EvaluateCustomsOriginCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new EvaluateCustomsOriginCommand(invoiceId)
        {
            Locale = reader.ReadString(body, "locale").Value,
            CustomsAuthNumber = reader.ReadString(body, "customs_auth_number").Value,
            Apply = reader.ReadBoolean(body, "apply").Value ?? false,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
