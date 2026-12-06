// <copyright file="UpdatePreferencesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Validates <see cref="UpdatePreferencesCommand"/>: the body is checked against the in-code schema of the group, then
/// "invoice.default_payment_term_id" must reference an existing payment term (Laravel "exists:payment_terms,id").
/// </summary>
public sealed class UpdatePreferencesCommandValidator : AbstractValidator<UpdatePreferencesCommand>
{
    /// <summary>
    /// The preference group that holds the default payment term.
    /// </summary>
    public const string InvoiceGroup = "invoice";

    /// <summary>
    /// The preference that holds the default payment term.
    /// </summary>
    public const string DefaultPaymentTermKey = "default_payment_term_id";

    private readonly IRepository<PaymentTerm> _paymentTerms;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePreferencesCommandValidator"/> class.
    /// </summary>
    /// <param name="paymentTerms">The payment term repository.</param>
    public UpdatePreferencesCommandValidator(IRepository<PaymentTerm> paymentTerms)
    {
        _paymentTerms = paymentTerms;

        _ = RuleFor(c => c).Custom((command, context) =>
        {
            foreach (var (path, messages) in PreferenceChecker.Check(command.Group, command.Body).Errors)
            {
                foreach (var message in messages)
                {
                    context.AddFailure(path, message);
                }
            }
        });
        _ = RuleFor(c => c).CustomAsync(CheckPaymentTermAsync);
    }

    private static bool TryReadPaymentTerm(UpdatePreferencesCommand command, out Guid id)
    {
        id = Guid.Empty;
        return IsInvoiceObject(command)
            && command.Body.TryGetProperty(DefaultPaymentTermKey, out var value)
            && value.ValueKind == JsonValueKind.String
            && Guid.TryParseExact(value.GetString()!.Trim(), "D", out id);
    }

    private static bool IsInvoiceObject(UpdatePreferencesCommand command) =>
        string.Equals(command.Group, InvoiceGroup, StringComparison.Ordinal) && command.Body.ValueKind == JsonValueKind.Object;

    private async Task CheckPaymentTermAsync(UpdatePreferencesCommand command, ValidationContext<UpdatePreferencesCommand> context, CancellationToken cancellationToken)
    {
        if (TryReadPaymentTerm(command, out var id)
            && !await _paymentTerms.AnyAsync(term => term.Id == id, cancellationToken).ConfigureAwait(false))
        {
            context.AddFailure(DefaultPaymentTermKey, "The selected default payment term id is invalid.");
        }
    }
}
