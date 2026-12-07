// <copyright file="InvoicePaymentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a payment request body, read with absent, null or value semantics.
/// </summary>
public sealed class InvoicePaymentPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RecordInvoicePaymentCommand _template;

    private InvoicePaymentPayload(JsonFieldReader reader, RecordInvoicePaymentCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static InvoicePaymentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new RecordInvoicePaymentCommand(Guid.Empty)
        {
            Amount = reader.ReadDecimal(body, "amount"),
            PaidAt = reader.ReadDateOnly(body, "paid_at"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            Reference = reader.ReadString(body, "reference"),
            Notes = reader.ReadString(body, "notes"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
        };
        return new InvoicePaymentPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordInvoicePaymentCommand> EnsureTypesAsync(RecordInvoicePaymentCommand command, IValidator<RecordInvoicePaymentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the record command.
    /// </summary>
    /// <param name="invoiceId">The invoice that is paid.</param>
    /// <returns>The command.</returns>
    public RecordInvoicePaymentCommand ToCommand(Guid invoiceId) => _template with { InvoiceId = invoiceId };
}
