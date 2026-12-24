// <copyright file="SaveCustomsMasterRecordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FluentValidation;

namespace FatturaFacile.Application.Customs;

/// <summary>Validates <see cref="SaveCustomsMasterRecordCommand"/>.</summary>
public sealed class SaveCustomsMasterRecordCommandValidator : AbstractValidator<SaveCustomsMasterRecordCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCustomsMasterRecordCommandValidator"/> class.</summary>
    public SaveCustomsMasterRecordCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveCustomsMasterRecordCommand command, ValidationContext<SaveCustomsMasterRecordCommand> context)
    {
        var creating = command.Id is null;
        var statistical = string.Equals(command.DataType, CustomsMasterDataTypes.StatisticalKeys, StringComparison.Ordinal);
        if (creating && !command.Code.HasValue)
        {
            CustomsChecks.Required(context, "code");
        }

        CustomsChecks.Text(context, "code", command.Code, 12, notNull: true);
        if (statistical)
        {
            if (creating && !command.TariffCode.HasValue)
            {
                CustomsChecks.Required(context, "tariff_code");
            }

            CustomsChecks.Text(context, "tariff_code", command.TariffCode, 12, notNull: true);
        }
        else if (command.TariffCode.Value is not null)
        {
            context.AddFailure("tariff_code", "The tariff code field is prohibited.");
        }

        CustomsChecks.Text(context, "name_de", command.NameDe, 500);
        CustomsChecks.Text(context, "name_fr", command.NameFr, 500);
        CustomsChecks.Text(context, "name_it", command.NameIt, 500);
        CustomsChecks.Text(context, "name_en", command.NameEn, 500);
        if (command.ValidTo.Value < command.ValidFrom.Value)
        {
            context.AddFailure("valid_to", "The valid to field must be a date after or equal to valid from.");
        }

        if (command.IsActive is { HasValue: true, Value: null })
        {
            CustomsChecks.Required(context, "is_active");
        }
    }
}
