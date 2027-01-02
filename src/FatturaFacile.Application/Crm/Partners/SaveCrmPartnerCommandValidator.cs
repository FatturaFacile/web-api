// <copyright file="SaveCrmPartnerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="SaveCrmPartnerCommand"/>.</summary>
public sealed class SaveCrmPartnerCommandValidator : AbstractValidator<SaveCrmPartnerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmPartnerCommandValidator"/> class.</summary>
    public SaveCrmPartnerCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.PartnerType).Must(v => CrmChoices.Allows(v, [.. CrmPartnerTypes.All])).OverridePropertyName("partner_type").WithMessage("The selected type is invalid.");
        _ = RuleFor(c => c.Status).Must(v => CrmChoices.Allows(v, [.. CrmPartnerStatuses.All])).OverridePropertyName("status").WithMessage("The selected status is invalid.");
        _ = RuleFor(c => c.ContactEmail.Value).EmailAddress().MaximumLength(190).OverridePropertyName("contact_email");
    }
}
