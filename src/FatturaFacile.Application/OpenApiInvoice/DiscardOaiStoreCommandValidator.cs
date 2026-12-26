// <copyright file="DiscardOaiStoreCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="DiscardOaiStoreCommand"/>.</summary>
public sealed class DiscardOaiStoreCommandValidator : AbstractValidator<DiscardOaiStoreCommand>
{
    private static readonly string[] Reasons =
    [
        "pem-hardware-problems", "pem-software-problems", "pem-communication-problems", "pem-lifecycle-end", "contract-terminated", "integrity-failure", "other",
    ];

    /// <summary>Initializes a new instance of the <see cref="DiscardOaiStoreCommandValidator"/> class.</summary>
    public DiscardOaiStoreCommandValidator()
    {
        _ = RuleFor(c => c.StoreId).NotEmpty().MaximumLength(80).OverridePropertyName("store_id");
        _ = RuleFor(c => c.Reason)
            .Must(r => Reasons.Contains(r, StringComparer.Ordinal))
            .When(c => !string.IsNullOrEmpty(c.Reason))
            .WithMessage("The selected reason is invalid.")
            .OverridePropertyName("reason");
    }
}
