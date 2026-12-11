// <copyright file="CreateContractVersionFromTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Validates <see cref="CreateContractVersionFromTemplateCommand"/> (Laravel "StoreVersionFromTemplateRequest"): the template
/// belongs to the company and the variables are plain values.
/// </summary>
public sealed class CreateContractVersionFromTemplateCommandValidator : AbstractValidator<CreateContractVersionFromTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateContractVersionFromTemplateCommandValidator"/> class.
    /// </summary>
    /// <param name="templates">The templates.</param>
    public CreateContractVersionFromTemplateCommandValidator(IRepository<ContractTemplate> templates)
    {
        ArgumentNullException.ThrowIfNull(templates);
        _ = RuleFor(c => c.TemplateId).NotEmpty();
        _ = RuleFor(c => c.TemplateId)
            .MustAsync(async (id, cancellationToken) => id is null || await templates.AnyAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected template is invalid.");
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
