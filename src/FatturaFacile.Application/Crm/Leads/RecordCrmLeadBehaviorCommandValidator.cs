// <copyright file="RecordCrmLeadBehaviorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Validates <see cref="RecordCrmLeadBehaviorCommand"/>.</summary>
public sealed class RecordCrmLeadBehaviorCommandValidator : AbstractValidator<RecordCrmLeadBehaviorCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCrmLeadBehaviorCommandValidator"/> class.</summary>
    public RecordCrmLeadBehaviorCommandValidator()
    {
        _ = RuleFor(c => c.Event).Must(v => v is not null && CrmChoices.Allows(v, "email_open", "catalog_download", "site_visit")).OverridePropertyName("event").WithMessage("The event is not valid.");
        _ = RuleFor(c => c.Count).InclusiveBetween(1, 100).OverridePropertyName("count");
    }
}
