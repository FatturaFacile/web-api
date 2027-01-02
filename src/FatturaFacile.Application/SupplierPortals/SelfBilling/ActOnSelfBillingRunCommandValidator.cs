// <copyright file="ActOnSelfBillingRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;
using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Cancelling needs a reason; an SDI outcome is one of three, and a rejection says why.</summary>
public sealed class ActOnSelfBillingRunCommandValidator : AbstractValidator<ActOnSelfBillingRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ActOnSelfBillingRunCommandValidator"/> class.</summary>
    public ActOnSelfBillingRunCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => string.Equals(c.Step, "cancel", StringComparison.Ordinal));
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
        _ = RuleFor(c => c.Outcome)
            .NotEmpty()
            .Must(o => string.Equals(o, SelfBillingVocabulary.SdiDelivered, StringComparison.Ordinal) || string.Equals(o, SelfBillingVocabulary.SdiAccepted, StringComparison.Ordinal) || string.Equals(o, SelfBillingVocabulary.SdiRejected, StringComparison.Ordinal))
            .When(c => string.Equals(c.Step, "sdi-outcome", StringComparison.Ordinal));
        _ = RuleFor(c => c.Message).NotEmpty().When(c => string.Equals(c.Outcome, SelfBillingVocabulary.SdiRejected, StringComparison.Ordinal));
        _ = RuleFor(c => c.Message).MaximumLength(1000);
    }
}
