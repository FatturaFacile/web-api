// <copyright file="SaveCrmPipelineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Validates <see cref="SaveCrmPipelineCommand"/>.</summary>
public sealed class SaveCrmPipelineCommandValidator : AbstractValidator<SaveCrmPipelineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmPipelineCommandValidator"/> class.</summary>
    public SaveCrmPipelineCommandValidator()
    {
        _ = RuleFor(c => c.Code.Value).NotEmpty().MaximumLength(40).Matches("^[a-z0-9_]+$").OverridePropertyName("code").When(c => c.Id is null);
        _ = RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(150).OverridePropertyName("name").When(c => c.Id is null || c.Name.HasValue);
        _ = RuleFor(c => c.BusinessLine.Value).MaximumLength(100).OverridePropertyName("business_line");
        _ = RuleFor(c => c.Market.Value).MaximumLength(50).OverridePropertyName("market");
        _ = RuleFor(c => c.Currency.Value).Length(3).OverridePropertyName("currency").When(c => c.Currency.Value is not null);
        _ = RuleFor(c => c.Sequence.Value).GreaterThanOrEqualTo(0).OverridePropertyName("sequence").When(c => c.Sequence.Value is not null);
    }
}
