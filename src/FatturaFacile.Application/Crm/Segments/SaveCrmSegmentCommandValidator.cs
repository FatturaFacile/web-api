// <copyright file="SaveCrmSegmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Validates <see cref="SaveCrmSegmentCommand"/>.</summary>
public sealed class SaveCrmSegmentCommandValidator : AbstractValidator<SaveCrmSegmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmSegmentCommandValidator"/> class.</summary>
    public SaveCrmSegmentCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Description.Value).MaximumLength(1000).OverridePropertyName("description");
        _ = RuleFor(c => c.Entity).NotEmpty().When(c => c.Id is null).OverridePropertyName("entity");
        _ = RuleFor(c => c.Entity)
            .Must(e => CrmChoices.Allows(e, CrmSegmentEntities.Contacts, CrmSegmentEntities.Leads))
            .OverridePropertyName("entity")
            .WithMessage("The selected entity is invalid.");
        _ = RuleFor(c => c.Filters).NotNull().When(c => c.Id is null).OverridePropertyName("filters");
        _ = RuleFor(c => c.Filters)
            .Must(f => f is null || f.Value.ValueKind == JsonValueKind.Array)
            .OverridePropertyName("filters")
            .WithMessage("The filters must be a list.");
    }
}
