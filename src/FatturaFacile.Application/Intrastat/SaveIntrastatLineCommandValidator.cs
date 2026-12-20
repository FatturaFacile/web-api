// <copyright file="SaveIntrastatLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Validates <see cref="SaveIntrastatLineCommand"/>.</summary>
public sealed class SaveIntrastatLineCommandValidator : AbstractValidator<SaveIntrastatLineCommand>
{
    private const long AmountMax = 9_999_999_999_999;
    private const long QuantityMax = 9_999_999_999;
    private const int InvoiceNumberMax = 15;

    /// <summary>Initializes a new instance of the <see cref="SaveIntrastatLineCommandValidator"/> class.</summary>
    public SaveIntrastatLineCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveIntrastatLineCommand command, ValidationContext<SaveIntrastatLineCommand> context)
    {
        CheckSection(context, command.Section, creating: command.LineId is null);
        Countries(context, command);
        IntrastatChecks.Pattern(context, "partner_vat_number", command.PartnerVatNumber, IntrastatPatterns.PartnerVatNumber);
        IntrastatChecks.Whole(context, "amount_eur", command.AmountEur, AmountMax);
        IntrastatChecks.Whole(context, "amount_currency", command.AmountCurrency, AmountMax);
        IntrastatChecks.Whole(context, "net_mass_kg", command.NetMassKg, QuantityMax);
        IntrastatChecks.Whole(context, "supplementary_units", command.SupplementaryUnits, QuantityMax);
        IntrastatChecks.Whole(context, "statistical_value_eur", command.StatisticalValueEur, AmountMax);
        Listed(context, command);
        IntrastatChecks.Pattern(context, "transaction_nature_b", command.TransactionNatureB, IntrastatPatterns.OneDigit);
        IntrastatChecks.Pattern(context, "cn8_code", command.Cn8Code, IntrastatPatterns.Cn8);
        IntrastatChecks.Pattern(context, "service_code", command.ServiceCode, IntrastatPatterns.ServiceCode);
        IntrastatChecks.Text(context, "invoice_number", command.InvoiceNumber, InvoiceNumberMax);
        IntrastatChecks.Pattern(context, "invoice_number", command.InvoiceNumber, IntrastatPatterns.InvoiceNumber);
        Corrections(context, command);
        IntrastatChecks.Flag(context, "is_cancellation", command.IsCancellation);
    }

    private static void CheckSection(ValidationContext<SaveIntrastatLineCommand> context, Optional<int?> value, bool creating)
    {
        if (creating)
        {
            IntrastatChecks.RequiredNumber(context, "section", value, 1, 4, creating);
        }
        else if (value.HasValue && value.Value is not null)
        {
            context.AddFailure("section", "The section field is prohibited.");
        }
    }

    private static void Countries(ValidationContext<SaveIntrastatLineCommand> context, SaveIntrastatLineCommand command)
    {
        IntrastatChecks.Pattern(context, "partner_country_code", command.PartnerCountryCode, IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "goods_country_code", command.GoodsCountryCode, IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "origin_country_code", command.OriginCountryCode, IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "province_code", command.ProvinceCode, IntrastatPatterns.TwoLetters);
        IntrastatChecks.Pattern(context, "payment_country_code", command.PaymentCountryCode, IntrastatPatterns.TwoLetters);
    }

    private static void Listed(ValidationContext<SaveIntrastatLineCommand> context, SaveIntrastatLineCommand command)
    {
        var natures = new List<string>([.. IntrastatCodes.TransactionNatures.Keys, .. IntrastatCodes.TriangularNatureLetters.Keys]);
        IntrastatChecks.OneOf(context, "transaction_nature_a", command.TransactionNatureA, natures, required: false, creating: false);
        IntrastatChecks.OneOf(context, "delivery_terms", command.DeliveryTerms, [.. IntrastatCodes.DeliveryTermGroups.Keys], required: false, creating: false);
        IntrastatChecks.OneOf(context, "transport_mode", command.TransportMode, [.. IntrastatCodes.TransportModes.Keys], required: false, creating: false);
        IntrastatChecks.OneOf(context, "supply_mode", command.SupplyMode, [.. IntrastatCodes.SupplyModes.Keys], required: false, creating: false);
        IntrastatChecks.OneOf(context, "payment_method", command.PaymentMethod, [.. IntrastatCodes.PaymentMethods.Keys], required: false, creating: false);
        IntrastatChecks.OneOf(context, "sign", command.Sign, ["+", "-"], required: false, creating: false);
    }

    private static void Corrections(ValidationContext<SaveIntrastatLineCommand> context, SaveIntrastatLineCommand command)
    {
        IntrastatChecks.Number(context, "corrected_month", command.CorrectedMonth, 0, 12);
        IntrastatChecks.Number(context, "corrected_quarter", command.CorrectedQuarter, 0, 4);
        IntrastatChecks.Number(context, "corrected_year", command.CorrectedYear, 2000, 2099);
        IntrastatChecks.Pattern(context, "corrected_customs_section", command.CorrectedCustomsSection, IntrastatPatterns.UpToSixDigits);
        IntrastatChecks.Number(context, "corrected_protocol_year", command.CorrectedProtocolYear, 2000, 2099);
        IntrastatChecks.Pattern(context, "corrected_protocol_number", command.CorrectedProtocolNumber, IntrastatPatterns.UpToSixDigits);
        IntrastatChecks.Number(context, "corrected_line_number", command.CorrectedLineNumber, 1, 99999);
    }
}
