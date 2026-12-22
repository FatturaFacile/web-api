// <copyright file="UpdateSelfInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Esterometro;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="UpdateSelfInvoiceCommand"/> (Laravel "UpdateSelfInvoiceRequest").</summary>
public sealed class UpdateSelfInvoiceCommandValidator : AbstractValidator<UpdateSelfInvoiceCommand>
{
    private const int CountryLength = 2;
    private const int RecipientLength = 7;

    /// <summary>Initializes a new instance of the <see cref="UpdateSelfInvoiceCommandValidator"/> class.</summary>
    public UpdateSelfInvoiceCommandValidator()
    {
        this.Check<UpdateSelfInvoiceCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "document_type", command.DocumentType, Presence.RequiredWhenSent, SelfInvoiceDocumentTypes.All);
            ContractRules.Text(failures, "override_reason", command.OverrideReason, Presence.Optional, 500);
            ContractRules.Text(failures, "supplier_name", command.SupplierName, Presence.RequiredWhenSent, 200);
            ContractRules.Text(failures, "supplier_vat_number", command.SupplierVatNumber, Presence.Optional, 40);
            ContractRules.Text(failures, "supplier_fiscal_code", command.SupplierFiscalCode, Presence.Optional, 30);
            ExactLength(failures, "supplier_country_code", command.SupplierCountryCode, CountryLength);
            ContractRules.Text(failures, "original_invoice_number", command.OriginalInvoiceNumber, Presence.Optional, 80);
            ContractRules.Text(failures, "original_sdi_identifier", command.OriginalSdiIdentifier, Presence.Optional, 64);
            ExactLength(failures, "recipient_code", command.RecipientCode, RecipientLength);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }

    private static void ExactLength(ICollection<ValidationFailure> failures, string field, Optional<string?> value, int length)
    {
        if (!value.HasValue)
        {
            return;
        }

        if (!value.IsFilled())
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
        }
        else if (value.Value!.Length != length)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be {length.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }
}
