// <copyright file="GenerateIntrastatDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="GenerateIntrastatDeclarationCommand"/>.</summary>
public sealed class GenerateIntrastatDeclarationCommandValidator : AbstractValidator<GenerateIntrastatDeclarationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateIntrastatDeclarationCommandValidator"/> class.</summary>
    public GenerateIntrastatDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static Optional<string?> Sent(string? value) => new(value);

    private static void Validate(GenerateIntrastatDeclarationCommand command, ValidationContext<GenerateIntrastatDeclarationCommand> context)
    {
        IntrastatChecks.OneOf(context, "flow", command.Flow, IntrastatFlows.All, required: true, creating: true);
        IntrastatChecks.RequiredNumber(context, "year", command.Year, IntrastatRules.FirstSupportedYear, IntrastatRules.LastSupportedYear, creating: true);
        IntrastatChecks.OneOf(context, "periodicity", command.Periodicity, IntrastatPeriodicities.All, required: true, creating: true);
        IntrastatChecks.RequiredNumber(context, "period", command.Period, 1, 12, creating: true);
        IntrastatChecks.OneOf(context, "unclassified_as", command.UnclassifiedAs, IntrastatSupplyKinds.All, required: false, creating: false);
        IntrastatChecks.Flag(context, "includes_statistical_data", command.IncludesStatisticalData);
        IntrastatChecks.Flag(context, "has_annual_flows_above_20_million", command.HasAnnualFlowsAbove20Million);
        CheckDefaults(context, command.Defaults);
    }

    private static void CheckDefaults(ValidationContext<GenerateIntrastatDeclarationCommand> context, IntrastatLineDefaults values)
    {
        var natures = new List<string>([.. IntrastatCodes.TransactionNatures.Keys, .. IntrastatCodes.TriangularNatureLetters.Keys]);
        IntrastatChecks.OneOf(context, "defaults.transaction_nature_a", Sent(values.TransactionNatureA), natures, required: false, creating: false);
        IntrastatChecks.Pattern(context, "defaults.transaction_nature_b", Sent(values.TransactionNatureB), IntrastatPatterns.OneDigit);
        IntrastatChecks.OneOf(context, "defaults.delivery_terms", Sent(values.DeliveryTerms), [.. IntrastatCodes.DeliveryTermGroups.Keys], required: false, creating: false);
        IntrastatChecks.OneOf(context, "defaults.transport_mode", Sent(values.TransportMode), [.. IntrastatCodes.TransportModes.Keys], required: false, creating: false);
        IntrastatChecks.Pattern(context, "defaults.province_code", Sent(values.ProvinceCode), IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "defaults.payment_country_code", Sent(values.PaymentCountryCode), IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "defaults.service_code", Sent(values.ServiceCode), IntrastatPatterns.ServiceCode);
    }
}
