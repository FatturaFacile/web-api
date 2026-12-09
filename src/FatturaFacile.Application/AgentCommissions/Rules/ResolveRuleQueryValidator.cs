// <copyright file="ResolveRuleQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Validates the simulation of the rule precedence.
/// </summary>
public sealed class ResolveRuleQueryValidator : AbstractValidator<ResolveRuleQuery>
{
    /// <summary>The format of the day.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Initializes a new instance of the <see cref="ResolveRuleQueryValidator"/> class.
    /// </summary>
    public ResolveRuleQueryValidator()
    {
        _ = RuleFor(q => q.AgentProfileId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage(q => string.IsNullOrWhiteSpace(q.AgentProfileId) ? "The agent profile id field is required." : "The agent profile id field must be a valid UUID.")
            .OverridePropertyName("agent_profile_id");
        _ = RuleFor(q => q.CustomerId)
            .Must(value => string.IsNullOrWhiteSpace(value) || Guid.TryParse(value, out _))
            .WithMessage("The customer id field must be a valid UUID.")
            .OverridePropertyName("customer_id");
        _ = RuleFor(q => q.ProductCategoryId)
            .Must(value => string.IsNullOrWhiteSpace(value) || Guid.TryParse(value, out _))
            .WithMessage("The product category id field must be a valid UUID.")
            .OverridePropertyName("product_category_id");
        _ = RuleFor(q => q.Date)
            .Must(value => string.IsNullOrWhiteSpace(value) || DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .WithMessage("The date field must match the format Y-m-d.")
            .OverridePropertyName("date");
    }
}
