// <copyright file="CreditReleasePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request body that releases the credit block of a sales order.
/// </summary>
public sealed class CreditReleasePayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReleaseSalesOrderCreditCommand _template;

    private CreditReleasePayload(JsonFieldReader reader, ReleaseSalesOrderCreditCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypes"/>.</returns>
    public static CreditReleasePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ReleaseSalesOrderCreditCommand(Guid.Empty, reader.ReadString(body, "notes").Value);
        return new CreditReleasePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <param name="orderId">The order to release.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    public ReleaseSalesOrderCreditCommand EnsureTypes(Guid orderId, IValidator<ReleaseSalesOrderCreditCommand> validator) =>
        _reader.EnsureTypes(_template with { Id = orderId }, validator);
}
