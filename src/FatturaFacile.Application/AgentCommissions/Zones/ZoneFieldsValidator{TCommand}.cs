// <copyright file="ZoneFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// The rules shared by the commands that write zones.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class ZoneFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : ZoneFields
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ZoneFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the code and the name must be present.</param>
    protected ZoneFieldsValidator(bool isCreate)
    {
        RequiredText(c => c.Code, "code", CommissionZone.CodeMaxLength, c => isCreate || c.Code.HasValue);
        RequiredText(c => c.Name, "name", CommissionZone.NameMaxLength, c => isCreate || c.Name.HasValue);
        _ = RuleFor(c => c.Country.Value)
            .Must(value => value is null || value.Length == CommissionZone.CountryLength)
            .WithMessage($"The country field must be {CommissionZone.CountryLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .When(c => c.Country.HasValue)
            .OverridePropertyName("country");
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .WithMessage("The is active field must be true or false.")
            .When(c => c.IsActive.HasValue)
            .OverridePropertyName("is_active");
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var regions = command.Regions.Value;
            if (regions is null)
            {
                return;
            }

            if (regions.Count > CommissionZone.RegionsMaxCount)
            {
                context.AddFailure("regions", $"The regions field must not have more than {CommissionZone.RegionsMaxCount.ToString(CultureInfo.InvariantCulture)} items.");
            }

            for (var index = 0; index < regions.Count; index++)
            {
                if (regions[index].Length > CommissionZone.RegionMaxLength)
                {
                    var field = $"regions.{index.ToString(CultureInfo.InvariantCulture)}";
                    context.AddFailure(field, $"The {field} field must not be greater than {CommissionZone.RegionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
                }
            }
        });
    }
}
