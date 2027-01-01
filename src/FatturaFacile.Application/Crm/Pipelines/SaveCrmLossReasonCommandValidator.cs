// <copyright file="SaveCrmLossReasonCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Validates <see cref="SaveCrmLossReasonCommand"/>.</summary>
public sealed class SaveCrmLossReasonCommandValidator : AbstractValidator<SaveCrmLossReasonCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmLossReasonCommandValidator"/> class.</summary>
    public SaveCrmLossReasonCommandValidator()
    {
        _ = RuleFor(c => c.Code.Value).NotEmpty().MaximumLength(50).Matches("^[a-z0-9_]+$").OverridePropertyName("code").When(c => c.Id is null);
        _ = RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(150).OverridePropertyName("name").When(c => c.Id is null || c.Name.HasValue);
        _ = RuleFor(c => c.Sequence.Value).GreaterThanOrEqualTo(0).OverridePropertyName("sequence").When(c => c.Sequence.Value is not null);
    }
}
