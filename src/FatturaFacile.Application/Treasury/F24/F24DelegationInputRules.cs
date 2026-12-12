// <copyright file="F24DelegationInputRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The form rules of a delegation (Laravel "F24DelegationRequest").</summary>
public static class F24DelegationInputRules
{
    private const int MaxLines = 200;
    private const decimal MaxAmount = TreasuryRules.MaxAmount;

    /// <summary>Checks the input.</summary>
    /// <param name="input">The input.</param>
    /// <param name="failures">The failures to add to.</param>
    public static void Check(F24DelegationInput input, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(input);
        ContractRules.Text(failures, "taxpayer_fiscal_code", input.TaxpayerFiscalCode, Presence.Required, 16);
        if (input.TaxpayerFiscalCode.Value is { Length: > 0 and < 11 })
        {
            ContractRules.Add(failures, "taxpayer_fiscal_code", "The taxpayer fiscal code field must be at least 11 characters.");
        }

        ContractRules.Text(failures, "taxpayer_name", input.TaxpayerName, Presence.Required, 60);
        ContractRules.Text(failures, "taxpayer_first_name", input.TaxpayerFirstName, Presence.Optional, 60);
        ContractRules.Text(failures, "taxpayer_birth_place", input.TaxpayerBirthPlace, Presence.Optional, 40);
        ContractRules.Text(failures, "taxpayer_birth_province", input.TaxpayerBirthProvince, Presence.Optional, 2);
        if (input.TaxpayerBirthProvince.Value is { Length: 1 })
        {
            ContractRules.Add(failures, "taxpayer_birth_province", "The taxpayer birth province field must be 2 characters.");
        }

        ContractRules.OneOf(failures, "taxpayer_gender", input.TaxpayerGender, Presence.Optional, ["M", "F", "m", "f"]);
        _ = ContractRules.Filled(failures, "payment_date", input.PaymentDate, Presence.Required);
        var lines = input.Lines.Value;
        if (lines is null || lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count > MaxLines)
        {
            ContractRules.Add(failures, "lines", "The lines field must not have more than 200 items.");
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(failures, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", lines[index]);
        }
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, string prefix, F24LineInput line)
    {
        ContractRules.OneOf(failures, prefix + "section", line.Section, Presence.Required, F24Sections.All);
        ContractRules.Text(failures, prefix + "tax_code", line.TaxCode, Presence.Required, 12);
        ContractRules.Text(failures, prefix + "institution_code", line.InstitutionCode, Presence.Optional, 20);
        ContractRules.Text(failures, prefix + "reference_number", line.ReferenceNumber, Presence.Optional, 20);
        ContractRules.Text(failures, prefix + "installment", line.Installment, Presence.Optional, 8);
        ContractRules.Text(failures, prefix + "reference_period", line.ReferencePeriod, Presence.Optional, 8);
        ContractRules.Text(failures, prefix + "reference_period_to", line.ReferencePeriodTo, Presence.Optional, 8);
        ContractRules.Text(failures, prefix + "reference_year", line.ReferenceYear, Presence.Optional, 4);
        ContractRules.Amount(failures, prefix + "debit_amount", line.DebitAmount, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, prefix + "credit_amount", line.CreditAmount, Presence.Optional, 0m, MaxAmount);
        ContractRules.OneOf(failures, prefix + "line_kind", line.LineKind, Presence.Optional, F24LineKinds.All);
        ContractRules.OneOf(failures, prefix + "source_type", line.SourceType, Presence.Optional, F24LineSources.All);
        ContractRules.Text(failures, prefix + "description", line.Description, Presence.Optional, 255);
        if (line.ImuFlags is { } flags)
        {
            ContractRules.Amount(failures, prefix + "imu_flags.deduction", new Optional<decimal?>(flags.Deduction), Presence.Optional, 0m, MaxAmount);
            if (flags.PropertiesCount is < 0 or > 999)
            {
                ContractRules.Add(failures, prefix + "imu_flags.properties_count", "The properties count field must be between 0 and 999.");
            }
        }
    }
}
