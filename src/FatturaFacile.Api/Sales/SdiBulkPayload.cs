// <copyright file="SdiBulkPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sdi.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The body of a bulk SDI transmission.
/// </summary>
public static class SdiBulkPayload
{
    /// <summary>
    /// Reads the body and rejects values of the wrong type.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransmitInvoicesToSdiCommand> ReadAsync(JsonElement body, IValidator<TransmitInvoicesToSdiCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransmitInvoicesToSdiCommand(reader.ReadStringList(body, "invoice_ids").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
