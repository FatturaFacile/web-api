// <copyright file="OverrideDropshipmentVatSchemeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Validates the override of the VAT scheme of a dropshipment (Laravel "OverrideDropshipmentVatSchemeRequest").
/// </summary>
public sealed class OverrideDropshipmentVatSchemeCommandValidator : AbstractValidator<OverrideDropshipmentVatSchemeCommand>
{
    /// <summary>
    /// The shortest reason accepted.
    /// </summary>
    public const int ReasonMinLength = 5;

    /// <summary>
    /// The longest reason accepted.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverrideDropshipmentVatSchemeCommandValidator"/> class.
    /// </summary>
    public OverrideDropshipmentVatSchemeCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.VatScheme))
            {
                context.AddFailure("vat_scheme", "The vat scheme field is required.");
            }
            else if (!DropshipVatSchemes.All.Contains(command.VatScheme.Trim(), StringComparer.Ordinal))
            {
                context.AddFailure("vat_scheme", "The selected vat scheme is invalid.");
            }

            var reason = command.Reason?.Trim();
            if (string.IsNullOrEmpty(reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (reason.Length < ReasonMinLength)
            {
                context.AddFailure("reason", "The reason field must be at least 5 characters.");
            }
            else if (reason.Length > ReasonMaxLength)
            {
                context.AddFailure("reason", "The reason field must not be greater than 500 characters.");
            }
        });
    }
}
