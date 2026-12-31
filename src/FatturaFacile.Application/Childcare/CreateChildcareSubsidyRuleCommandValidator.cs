// <copyright file="CreateChildcareSubsidyRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareSubsidyRuleCommand"/>.</summary>
public sealed class CreateChildcareSubsidyRuleCommandValidator : AbstractValidator<CreateChildcareSubsidyRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareSubsidyRuleCommandValidator"/> class.</summary>
    public CreateChildcareSubsidyRuleCommandValidator()
    {
        _ = RuleFor(x => x.Canton).NotEmpty()
            .Must(canton => canton is null || (canton.Length == 2 && canton.All(char.IsAsciiLetterUpper))).WithMessage("The canton must be two capital letters.");
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(x => x.Method).NotEmpty()
            .Must(method => method is null || ChildcareSubsidyMethods.All.Contains(method, StringComparer.Ordinal)).WithMessage("The selected method is invalid.");
        _ = RuleFor(x => x.Parameters).Must(p => p is { ValueKind: JsonValueKind.Object }).WithMessage("The parameters must be an object.");
        _ = RuleFor(x => x.ValidFrom).NotNull();
        _ = RuleFor(x => x.ValidTo)
            .Must((command, to) => to is null || command.ValidFrom is null || to >= command.ValidFrom)
            .WithMessage("The last day may not be before the first day.");
        _ = RuleFor(x => x.SourceReference).MaximumLength(500);
    }
}
