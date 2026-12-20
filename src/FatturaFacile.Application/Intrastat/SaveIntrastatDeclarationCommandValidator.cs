// <copyright file="SaveIntrastatDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="SaveIntrastatDeclarationCommand"/>.</summary>
public sealed class SaveIntrastatDeclarationCommandValidator : AbstractValidator<SaveIntrastatDeclarationCommand>
{
    private const int NotesMax = 2000;

    /// <summary>Initializes a new instance of the <see cref="SaveIntrastatDeclarationCommandValidator"/> class.</summary>
    public SaveIntrastatDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveIntrastatDeclarationCommand command, ValidationContext<SaveIntrastatDeclarationCommand> context)
    {
        var creating = command.Id is null;
        CheckFlow(context, command.Flow, creating);
        IntrastatChecks.RequiredNumber(context, "year", command.Year, IntrastatRules.FirstSupportedYear, IntrastatRules.LastSupportedYear, creating);
        IntrastatChecks.OneOf(context, "periodicity", command.Periodicity, IntrastatPeriodicities.All, required: true, creating);
        IntrastatChecks.RequiredNumber(context, "period", command.Period, 1, 12, creating);
        IntrastatChecks.Number(context, "reference_number", command.ReferenceNumber, 1, IntrastatRules.MaxReferenceNumber);
        Code(context, "content_code", command.ContentCode, IntrastatCodes.IsContentCode);
        Code(context, "special_case_code", command.SpecialCaseCode, IntrastatCodes.IsSpecialCaseCode);
        IntrastatChecks.Pattern(context, "obligated_vat_number", command.ObligatedVatNumber, IntrastatPatterns.ItalianVatNumber);
        IntrastatChecks.Pattern(context, "delegate_vat_number", command.DelegateVatNumber, IntrastatPatterns.ItalianVatNumber);
        IntrastatChecks.Flag(context, "includes_statistical_data", command.IncludesStatisticalData);
        IntrastatChecks.Flag(context, "has_annual_flows_above_20_million", command.HasAnnualFlowsAbove20Million);
        IntrastatChecks.Text(context, "notes", command.Notes, NotesMax);
    }

    private static void CheckFlow(ValidationContext<SaveIntrastatDeclarationCommand> context, Optional<string?> value, bool creating)
    {
        if (creating)
        {
            IntrastatChecks.OneOf(context, "flow", value, IntrastatFlows.All, required: true, creating);
        }
        else if (value.HasValue && value.Value is not null)
        {
            context.AddFailure("flow", "The flow field is prohibited.");
        }
    }

    private static void Code(ValidationContext<SaveIntrastatDeclarationCommand> context, string field, Optional<int?> value, Func<int, bool> isListed)
    {
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is not { } code)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be an integer.");
        }
        else if (!isListed(code))
        {
            context.AddFailure(field, $"The selected {field.Replace('_', ' ')} is invalid.");
        }
    }
}
