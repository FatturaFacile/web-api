// <copyright file="ReorderCrmRoutingRulesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="ReorderCrmRoutingRulesCommand"/>.</summary>
public sealed class ReorderCrmRoutingRulesCommandValidator : AbstractValidator<ReorderCrmRoutingRulesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReorderCrmRoutingRulesCommandValidator"/> class.</summary>
    public ReorderCrmRoutingRulesCommandValidator()
    {
        _ = RuleFor(c => c.Ids).NotEmpty().Must(v => v is null || v.Distinct().Take(v.Count + 1).Count() == v.Count).OverridePropertyName("ids");
    }
}
