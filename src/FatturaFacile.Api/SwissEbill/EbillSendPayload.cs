// <copyright file="EbillSendPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Transmissions;

namespace FatturaFacile.Api.SwissEbill;

/// <summary>
/// The optional body of an eBill submission.
/// </summary>
public static class EbillSendPayload
{
    /// <summary>
    /// Reads the command; "issuer_id" is the only field.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The payload has type errors.</exception>
    public static SendEbillInvoiceCommand Read(Guid invoiceId, JsonElement body)
    {
        var reader = new JsonFieldReader();
        var issuerId = reader.ReadGuid(body, "issuer_id").Value;
        return reader.TypeErrors.Count == 0
            ? new SendEbillInvoiceCommand(invoiceId, issuerId)
            : throw new RequestValidationException(reader.TypeErrors);
    }
}
