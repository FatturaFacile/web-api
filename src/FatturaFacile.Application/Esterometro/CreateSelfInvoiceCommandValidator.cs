// <copyright file="CreateSelfInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Esterometro;
using FluentValidation;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="CreateSelfInvoiceCommand"/> (Laravel "StoreSelfInvoiceRequest").</summary>
public sealed class CreateSelfInvoiceCommandValidator : AbstractValidator<CreateSelfInvoiceCommand>
{
    private const decimal MaxPercent = 100m;

    /// <summary>Initializes a new instance of the <see cref="CreateSelfInvoiceCommandValidator"/> class.</summary>
    public CreateSelfInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.DocumentType).NotEmpty().WithMessage("The document type field is required.").OverridePropertyName("document_type");
        _ = RuleFor(c => c.DocumentType)
            .Must(t => SelfInvoiceDocumentTypes.All.Contains(t, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.DocumentType))
            .WithMessage("The selected document type is invalid.")
            .OverridePropertyName("document_type");
        _ = RuleFor(c => c.TransactionNature)
            .Must(n => TransactionNatures.All.Contains(n, StringComparer.Ordinal)).When(c => c.TransactionNature is not null)
            .WithMessage("The selected transaction nature is invalid.")
            .OverridePropertyName("transaction_nature");
        _ = RuleFor(c => c.OverrideReason).MaximumLength(500).WithMessage("The override reason field must not be greater than 500 characters.").OverridePropertyName("override_reason");
        _ = RuleFor(c => c.RegularizationTrigger)
            .Must(t => SelfInvoiceDeadlines.Triggers.Contains(t, StringComparer.Ordinal)).When(c => c.RegularizationTrigger is not null)
            .WithMessage("The selected regularization trigger is invalid.")
            .OverridePropertyName("regularization_trigger");
        _ = RuleFor(c => c.IntegrationDate).NotNull().WithMessage("The integration date field is required.").OverridePropertyName("integration_date");
        _ = When(c => !SelfInvoiceDocumentTypes.IsSameParty(c.DocumentType ?? string.Empty), () =>
        {
            _ = RuleFor(c => c.SupplierCountryCode).NotEmpty().WithMessage("The supplier country code field is required when document type is not TD21, TD27.").OverridePropertyName("supplier_country_code");
            _ = RuleFor(c => c.SupplierName).NotEmpty().WithMessage("The supplier name field is required when document type is not TD21, TD27.").OverridePropertyName("supplier_name");
        });
        _ = RuleFor(c => c.SupplierCountryCode).Length(2).When(c => !string.IsNullOrEmpty(c.SupplierCountryCode)).WithMessage("The supplier country code field must be 2 characters.").OverridePropertyName("supplier_country_code");
        _ = RuleFor(c => c.SupplierName).MaximumLength(200).WithMessage("The supplier name field must not be greater than 200 characters.").OverridePropertyName("supplier_name");
        _ = RuleFor(c => c.SupplierVatNumber).MaximumLength(40).WithMessage("The supplier vat number field must not be greater than 40 characters.").OverridePropertyName("supplier_vat_number");
        _ = RuleFor(c => c.SupplierFiscalCode).MaximumLength(30).WithMessage("The supplier fiscal code field must not be greater than 30 characters.").OverridePropertyName("supplier_fiscal_code");
        _ = RuleFor(c => c.OriginalInvoiceNumber).MaximumLength(80).WithMessage("The original invoice number field must not be greater than 80 characters.").OverridePropertyName("original_invoice_number");
        _ = RuleFor(c => c.OriginalSdiIdentifier).MaximumLength(64).WithMessage("The original sdi identifier field must not be greater than 64 characters.").OverridePropertyName("original_sdi_identifier");
        _ = RuleFor(c => c.OriginalCurrency).Length(3).When(c => c.OriginalCurrency is not null).WithMessage("The original currency field must be 3 characters.").OverridePropertyName("original_currency");
        _ = RuleFor(c => c.ExchangeRate).GreaterThan(0m).When(c => c.ExchangeRate is not null).WithMessage("The exchange rate field must be greater than 0.").OverridePropertyName("exchange_rate");
        _ = RuleFor(c => c.Notes).MaximumLength(2000).WithMessage("The notes field must not be greater than 2000 characters.").OverridePropertyName("notes");
        _ = RuleFor(c => c.Lines)
            .Must(lines => lines is { Count: > 0 })
            .WithMessage("The lines field is required.")
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines).Custom(CheckLines).When(c => c.Lines is { Count: > 0 });
    }

    private static void CheckLines(IReadOnlyList<SelfInvoiceLineInput>? lines, ValidationContext<CreateSelfInvoiceCommand> context)
    {
        for (var index = 0; index < lines!.Count; index++)
        {
            CheckLine(lines[index], index, context);
        }
    }

    private static void CheckLine(SelfInvoiceLineInput line, int index, ValidationContext<CreateSelfInvoiceCommand> context)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
        if (string.IsNullOrWhiteSpace(line.Description))
        {
            context.AddFailure(prefix + "description", $"The {prefix}description field is required.");
        }
        else if (line.Description.Length > 1000)
        {
            context.AddFailure(prefix + "description", $"The {prefix}description field must not be greater than 1000 characters.");
        }

        if (line.TransactionNature is not null && !TransactionNatures.All.Contains(line.TransactionNature, StringComparer.Ordinal))
        {
            context.AddFailure(prefix + "transaction_nature", $"The selected {prefix}transaction nature is invalid.");
        }

        if (line.Quantity is <= 0m)
        {
            context.AddFailure(prefix + "quantity", $"The {prefix}quantity field must be greater than 0.");
        }

        if (line.UnitPriceOriginal is null)
        {
            context.AddFailure(prefix + "unit_price_original", $"The {prefix}unit price original field is required.");
        }
        else if (line.UnitPriceOriginal < 0m)
        {
            context.AddFailure(prefix + "unit_price_original", $"The {prefix}unit price original field must be at least 0.");
        }

        if (line.TaxableAmountOriginal is < 0m)
        {
            context.AddFailure(prefix + "taxable_amount_original", $"The {prefix}taxable amount original field must be at least 0.");
        }

        if (line.VatRate is null)
        {
            context.AddFailure(prefix + "vat_rate", $"The {prefix}vat rate field is required.");
        }
        else if (line.VatRate is < 0m or > MaxPercent)
        {
            context.AddFailure(prefix + "vat_rate", $"The {prefix}vat rate field must be between 0 and 100.");
        }

        if (line.VatNature is { Length: > 10 })
        {
            context.AddFailure(prefix + "vat_nature", $"The {prefix}vat nature field must not be greater than 10 characters.");
        }

        if (line.DeductibilityPercent is < 0m or > MaxPercent)
        {
            context.AddFailure(prefix + "deductibility_percent", $"The {prefix}deductibility percent field must be between 0 and 100.");
        }

        if (line.NormativeReference is { Length: > 190 })
        {
            context.AddFailure(prefix + "normative_reference", $"The {prefix}normative reference field must not be greater than 190 characters.");
        }
    }
}
