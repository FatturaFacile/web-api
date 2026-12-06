// <copyright file="InvoicePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of an invoice request body, read with absent, null or value semantics. The "invoice_number" sent by a client
/// is ignored: the series assigns the number.
/// </summary>
public sealed class InvoicePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateInvoiceCommand _command;

    private InvoicePayload(JsonFieldReader reader, CreateInvoiceCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static InvoicePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInvoiceCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            InvoiceType = reader.ReadString(body, "invoice_type"),
            RelatedInvoiceId = reader.ReadGuid(body, "related_invoice_id"),
            Date = reader.ReadDateOnly(body, "date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Currency = reader.ReadString(body, "currency"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            PaymentTermId = reader.ReadGuid(body, "payment_term_id"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            SplitPayment = reader.ReadBoolean(body, "split_payment"),
            ReverseCharge = reader.ReadBoolean(body, "reverse_charge"),
            Notes = reader.ReadString(body, "notes"),
            Locale = reader.ReadString(body, "locale"),
            Items = InvoiceLinePayload.ReadItems(reader, body),
            DeclarationOfIntentId = reader.ReadGuid(body, "declaration_of_intent_id"),
            FreeTradeAgreementId = reader.ReadGuid(body, "free_trade_agreement_id"),
            OriginDeclarationText = reader.ReadString(body, "origin_declaration_text"),
            DutyExemptionEligible = reader.ReadBoolean(body, "duty_exemption_eligible"),
            Incoterm = reader.ReadString(body, "incoterm"),
            IncotermPlace = reader.ReadString(body, "incoterm_place"),
            FreightAmount = reader.ReadDecimal(body, "freight_amount"),
            InsuranceAmount = reader.ReadDecimal(body, "insurance_amount"),
        };
        return new InvoicePayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateInvoiceCommand> EnsureTypesAsync(IValidator<CreateInvoiceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
