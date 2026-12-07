// <copyright file="Us1099Errors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// The refusals of the US 1099 data, with the codes the translations use.
/// </summary>
public static class Us1099Errors
{
    /// <summary>
    /// The code of a recipient that does not exist.
    /// </summary>
    public const string RecipientNotFound = "ledger_us_1099_recipient_not_found";

    /// <summary>
    /// The code of a payment that does not exist.
    /// </summary>
    public const string PaymentNotFound = "ledger_us_1099_payment_not_found";

    /// <summary>
    /// Creates the refusal of a recipient that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RecipientMissing() =>
        new(RecipientNotFound, "The US 1099 recipient does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a payment that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException PaymentMissing() =>
        new(PaymentNotFound, "The US 1099 payment does not exist.", parameters: null);

    /// <summary>
    /// Creates a validation refusal on a field.
    /// </summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);

    /// <summary>
    /// Creates the refusal of a box that does not belong to the form.
    /// </summary>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException BoxOutsideForm() => Refuse("box", "The selected box is invalid for the form.");
}
