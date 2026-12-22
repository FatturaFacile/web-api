// <copyright file="SaveSelfInvoiceSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="SaveSelfInvoiceSettingsCommand"/> (Laravel "UpdateEsterometroSettingsRequest").</summary>
public sealed class SaveSelfInvoiceSettingsCommandValidator : AbstractValidator<SaveSelfInvoiceSettingsCommand>
{
    private const int MinPadding = 3;
    private const int MaxPadding = 8;
    private const int RecipientLength = 7;

    private static readonly string[] GenerateModes = ["auto_draft", "auto_validate", "manual"];
    private static readonly string[] SignatureFormats = ["none", "cades", "xades"];

    /// <summary>Initializes a new instance of the <see cref="SaveSelfInvoiceSettingsCommandValidator"/> class.</summary>
    public SaveSelfInvoiceSettingsCommandValidator()
    {
        this.Check<SaveSelfInvoiceSettingsCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "auto_generate_mode", command.AutoGenerateMode, Presence.RequiredWhenSent, GenerateModes);
            Flag(failures, "auto_post_vat_registers", command.AutoPostVatRegisters);
            Flag(failures, "auto_post_journal", command.AutoPostJournal);
            ContractRules.Text(failures, "sales_vat_section_code", command.SalesVatSectionCode, Presence.RequiredWhenSent, 20);
            ContractRules.Text(failures, "purchase_vat_section_code", command.PurchaseVatSectionCode, Presence.RequiredWhenSent, 20);
            ContractRules.Text(failures, "numbering_prefix", command.NumberingPrefix, Presence.RequiredWhenSent, 20);
            if (ContractRules.Filled(failures, "numbering_padding", command.NumberingPadding, Presence.RequiredWhenSent) && command.NumberingPadding.Value is < MinPadding or > MaxPadding)
            {
                ContractRules.Add(failures, "numbering_padding", "The numbering padding field must be between 3 and 8.");
            }

            if (command.DefaultRecipientCode.IsFilled() && command.DefaultRecipientCode.Value!.Length != RecipientLength)
            {
                ContractRules.Add(failures, "default_recipient_code", "The default recipient code field must be 7 characters.");
            }
            else if (command.DefaultRecipientCode.HasValue && !command.DefaultRecipientCode.IsFilled())
            {
                ContractRules.Add(failures, "default_recipient_code", "The default recipient code field is required.");
            }

            Flag(failures, "use_tenant_sdi_code", command.UseTenantSdiCode);
            ContractRules.OneOf(failures, "signature_format", command.SignatureFormat, Presence.RequiredWhenSent, SignatureFormats);
        });
    }

    private static void Flag(ICollection<ValidationFailure> failures, string field, Optional<bool?> value) =>
        _ = ContractRules.Filled(failures, field, value, Presence.RequiredWhenSent);
}
