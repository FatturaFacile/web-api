// <copyright file="SaveQuoteApprovalTierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="SaveQuoteApprovalTierCommand"/> (Laravel "SaveQuoteApprovalTierRequest"): the fields are required on
/// creation and optional on update, and the level is unique among the tiers of the tenant.
/// </summary>
public sealed class SaveQuoteApprovalTierCommandValidator : AbstractValidator<SaveQuoteApprovalTierCommand>
{
    private readonly IRepository<QuoteApprovalTier> _tiers;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveQuoteApprovalTierCommandValidator"/> class.
    /// </summary>
    /// <param name="tiers">The approval tiers.</param>
    public SaveQuoteApprovalTierCommandValidator(IRepository<QuoteApprovalTier> tiers)
    {
        _tiers = tiers;

        _ = When(c => c.Id is null || c.Level.HasValue, () =>
            RuleFor(c => c.Level.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The level field is required.")
                .Must(level => level >= QuoteApprovalTier.MinLevel)
                .WithMessage("The level field must be at least 1.")
                .Must(level => level <= QuoteApprovalTier.MaxLevel)
                .WithMessage("The level field must not be greater than 20.")
                .MustAsync(IsLevelAvailableAsync)
                .WithMessage("The level has already been taken.")
                .OverridePropertyName("level"));

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .MaximumLength(QuoteApprovalTier.NameMaxLength)
                .WithMessage("The name field must not be greater than 100 characters.")
                .OverridePropertyName("name"));

        _ = When(c => c.Id is null || c.ApproverRole.HasValue, () =>
            RuleFor(c => c.ApproverRole.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The approver role field is required.")
                .MaximumLength(QuoteApprovalTier.RoleMaxLength)
                .WithMessage("The approver role field must not be greater than 50 characters.")
                .OverridePropertyName("approver_role"));

        AddPercent(c => c.MaxLineDiscountPercent.Value, "max_line_discount_percent", "max line discount percent", 0m);
        AddPercent(c => c.MaxGlobalDiscountPercent.Value, "max_global_discount_percent", "max global discount percent", 0m);
        AddPercent(c => c.MinMarginPercent.Value, "min_margin_percent", "min margin percent", QuoteApprovalTier.MinMarginLimit);
    }

    private void AddPercent(System.Linq.Expressions.Expression<Func<SaveQuoteApprovalTierCommand, decimal?>> selector, string field, string label, decimal minimum)
    {
        _ = When(c => selector.Compile()(c) is not null, () =>
            RuleFor(selector)
                .Cascade(CascadeMode.Stop)
                .Must(value => value >= minimum)
                .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The {label} field must be at least {minimum:0}."))
                .Must(value => value <= QuoteApprovalTier.MaxPercentLimit)
                .WithMessage($"The {label} field must not be greater than 100.")
                .OverridePropertyName(field));
    }

    private async Task<bool> IsLevelAvailableAsync(SaveQuoteApprovalTierCommand command, int? level, CancellationToken cancellationToken)
    {
        var id = command.Id;
        return !await _tiers.AnyAsync(t => t.Level == level && t.Id != id, cancellationToken).ConfigureAwait(false);
    }
}
