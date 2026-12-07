// <copyright file="CalculateSwissVatPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SwissVat;
using FluentValidation;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Validates <see cref="CalculateSwissVatPeriodCommand"/> with the rules of Laravel "CalculateSwissVatReturnRequest": the year is
/// between 2018 and 2100, the period between 1 and 12, the type, method and basis are known values, the box 235 reductions are not
/// negative and every line carries its amounts (errors are keyed like "sales_lines.0.net_amount").
/// </summary>
public sealed class CalculateSwissVatPeriodCommandValidator : AbstractValidator<CalculateSwissVatPeriodCommand>
{
    /// <summary>
    /// The first fiscal year that can be calculated.
    /// </summary>
    public const int FirstYear = 2018;

    /// <summary>
    /// The last fiscal year that can be calculated.
    /// </summary>
    public const int LastYear = 2100;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateSwissVatPeriodCommandValidator"/> class.
    /// </summary>
    public CalculateSwissVatPeriodCommandValidator()
    {
        _ = RuleFor(c => c.FiscalYear)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal year field is required.")
            .InclusiveBetween(FirstYear, LastYear)
            .WithMessage("The fiscal year field must be between 2018 and 2100.")
            .OverridePropertyName("fiscal_year");
        _ = RuleFor(c => c.PeriodNumber)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The period number field is required.")
            .InclusiveBetween(1, 12)
            .WithMessage("The period number field must be between 1 and 12.")
            .OverridePropertyName("period_number");
        _ = When(c => c.PeriodType is not null, () =>
            RuleFor(c => c.PeriodType)
                .Must(SwissVatVocabulary.IsReportingFrequency)
                .WithMessage("The selected period type is invalid.")
                .OverridePropertyName("period_type"));
        _ = When(c => c.AccountingMethod is not null, () =>
            RuleFor(c => c.AccountingMethod)
                .Must(SwissVatVocabulary.IsAccountingMethod)
                .WithMessage("The selected accounting method is invalid.")
                .OverridePropertyName("accounting_method"));
        _ = When(c => c.ConsiderationBasis is not null, () =>
            RuleFor(c => c.ConsiderationBasis)
                .Must(SwissVatVocabulary.IsConsiderationBasis)
                .WithMessage("The selected consideration basis is invalid.")
                .OverridePropertyName("consideration_basis"));
        _ = When(c => c.ReductionsBox235 is not null, () =>
            RuleFor(c => c.ReductionsBox235)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The reductions box 235 field must be at least 0.")
                .OverridePropertyName("reductions_box_235"));
        _ = RuleFor(c => c).Custom(ValidateLines);
    }

    private static void ValidateLines(CalculateSwissVatPeriodCommand command, ValidationContext<CalculateSwissVatPeriodCommand> context)
    {
        Each(command.SalesLines, "sales_lines", context, SaleLine);
        Each(command.OtherFlows, "other_flows", context, SaleLine);
        Each(command.PurchaseLines, "purchase_lines", context, PurchaseLine);
    }

    private static void Each<T>(IReadOnlyList<T>? lines, string list, ValidationContext<CalculateSwissVatPeriodCommand> context, Action<T, string, ValidationContext<CalculateSwissVatPeriodCommand>> check)
    {
        for (var index = 0; index < (lines?.Count ?? 0); index++)
        {
            check(lines![index], string.Create(CultureInfo.InvariantCulture, $"{list}.{index}"), context);
        }
    }

    private static void SaleLine(SwissVatSaleLineData line, string path, ValidationContext<CalculateSwissVatPeriodCommand> context)
    {
        Require(line.NetAmount is not null, path, "net_amount", "is required", context);
        Require(line.TaxRate is null or (>= 0m and <= 100m), path, "tax_rate", "must be between 0 and 100", context);
        Require(line.SssRate is null or (>= SwissVatConfig.MinSssRate and <= SwissVatConfig.MaxSssRate), path, "sss_rate", "must be between 0.1 and 10", context);
        Require(line.ExemptionType is null || SwissVatSaleLineData.ExemptionTypes.Contains(line.ExemptionType, StringComparer.Ordinal), path, "exemption_type", "is invalid", context);
        Require(line.AfcBox is null || line.AfcBox.Length <= SwissVatTaxCode.AfcBoxMaxLength, path, "afc_box", "must not be greater than 10 characters", context);
    }

    private static void PurchaseLine(SwissVatPurchaseLineData line, string path, ValidationContext<CalculateSwissVatPeriodCommand> context)
    {
        Require(line.NetAmount is not null, path, "net_amount", "is required", context);
        Require(line.InputVatAmount is not null, path, "input_vat_amount", "is required", context);
        Require(line.AfcBox is null || line.AfcBox.Length <= SwissVatTaxCode.AfcBoxMaxLength, path, "afc_box", "must not be greater than 10 characters", context);
    }

    private static void Require(bool valid, string path, string field, string problem, ValidationContext<CalculateSwissVatPeriodCommand> context)
    {
        if (!valid)
        {
            var key = $"{path}.{field}";
            context.AddFailure(key, $"The {key.Replace('_', ' ').Replace('.', ' ')} field {problem}.");
        }
    }
}
