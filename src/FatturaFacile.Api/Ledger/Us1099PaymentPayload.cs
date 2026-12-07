// <copyright file="Us1099PaymentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Us1099;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of a 1099 payment (Laravel "Us1099Controller@storePayment" and "updatePayment"): "recipient_id", "supplier_payment_id",
/// "paid_on", "amount", "form_type", "box", "payment_method" and "reference".
/// </summary>
public sealed class Us1099PaymentPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveUs1099PaymentCommand _command;

    private Us1099PaymentPayload(JsonFieldReader reader, SaveUs1099PaymentCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static Us1099PaymentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUs1099PaymentCommand
        {
            RecipientId = reader.ReadGuid(body, "recipient_id"),
            SupplierPaymentId = reader.ReadGuid(body, "supplier_payment_id"),
            PaidOn = reader.ReadDateOnly(body, "paid_on"),
            Amount = reader.ReadDecimal(body, "amount"),
            FormType = reader.ReadString(body, "form_type"),
            Box = reader.ReadString(body, "box"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            Reference = reader.ReadString(body, "reference"),
        };
        return new Us1099PaymentPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The row to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveUs1099PaymentCommand> ToCommandAsync(Guid? id, IValidator<SaveUs1099PaymentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
