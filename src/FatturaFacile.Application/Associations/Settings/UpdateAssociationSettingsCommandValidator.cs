// <copyright file="UpdateAssociationSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>Each setting sent must be acceptable.</summary>
public sealed class UpdateAssociationSettingsCommandValidator : AbstractValidator<UpdateAssociationSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateAssociationSettingsCommandValidator"/> class.</summary>
    public UpdateAssociationSettingsCommandValidator()
    {
        _ = RuleFor(x => x.Values).Custom((values, context) =>
        {
            var probe = new AssociationSetting();
            foreach (var name in AssociationSettingFields.Names)
            {
                if (values.TryGetValue(name, out var value) && !AssociationSettingFields.TryApply(probe, name, value))
                {
                    context.AddFailure(name, $"The {name} field is not valid.");
                }
            }
        });
    }
}
