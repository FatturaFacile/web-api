// <copyright file="CrmLeadCreatedValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>Validates <see cref="CrmLeadCreated"/>.</summary>
public sealed class CrmLeadCreatedValidator : AbstractValidator<CrmLeadCreated>
{
    private const int NameMaxLength = 255;

    private static readonly string[] Sources = ["web", "referral", "campaign", "manual", "other"];

    /// <summary>Initializes a new instance of the <see cref="CrmLeadCreatedValidator"/> class.</summary>
    public CrmLeadCreatedValidator()
    {
        _ = RuleFor(e => e.CompanyName).NotEmpty().MaximumLength(NameMaxLength);
        _ = RuleFor(e => e.Source).Must(s => Sources.Contains(s, StringComparer.Ordinal));
        _ = RuleFor(e => e.ContactEmail).EmailAddress().When(e => e.ContactEmail is not null);
    }
}
