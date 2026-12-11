// <copyright file="PreviewContractTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Clauses;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Validates <see cref="PreviewContractTemplateQuery"/> (Laravel "StoreVersionFromTemplateRequest"): the variables are plain
/// values and the fallback ranks are between 1 and the highest rank.
/// </summary>
public sealed class PreviewContractTemplateQueryValidator : AbstractValidator<PreviewContractTemplateQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewContractTemplateQueryValidator"/> class.
    /// </summary>
    public PreviewContractTemplateQueryValidator()
    {
        _ = RuleFor(c => c.Variables)
            .Must(values => values!.Values.All(IsPlain))
            .When(c => c.Variables is not null)
            .WithMessage("The variables must be plain values.");
        _ = RuleFor(c => c.FallbackRanks)
            .Must(ranks => ranks!.Values.All(rank => rank is >= 1 and <= ContractAuthoringLimits.MaxFallbackRank))
            .When(c => c.FallbackRanks is not null)
            .WithMessage("The fallback ranks must be between 1 and 50.");
    }

    private static bool IsPlain(JsonElement value) =>
        value.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Undefined);
}
