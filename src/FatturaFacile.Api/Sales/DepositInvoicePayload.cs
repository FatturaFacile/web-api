// <copyright file="DepositInvoicePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a down-payment invoice request body, read with absent, null or value semantics.
/// </summary>
public sealed class DepositInvoicePayload
{
    private readonly JsonFieldReader _reader;
    private readonly DepositInvoiceCommand _template;

    private DepositInvoicePayload(JsonFieldReader reader, DepositInvoiceCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DepositInvoicePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new DepositInvoiceCommand(Guid.Empty) { Percentage = reader.ReadDecimal(body, "percentage") };
        return new DepositInvoicePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DepositInvoiceCommand> EnsureTypesAsync(DepositInvoiceCommand command, IValidator<DepositInvoiceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the deposit command.
    /// </summary>
    /// <param name="orderId">The order to invoice.</param>
    /// <returns>The command.</returns>
    public DepositInvoiceCommand ToCommand(Guid orderId) => _template with { OrderId = orderId };
}
