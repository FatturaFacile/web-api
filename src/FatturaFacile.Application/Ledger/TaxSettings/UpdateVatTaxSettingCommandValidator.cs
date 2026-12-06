// <copyright file="UpdateVatTaxSettingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// Validates <see cref="UpdateVatTaxSettingCommand"/> with the rules of Laravel "UpdateVatTaxSettingRequest".
/// </summary>
public sealed class UpdateVatTaxSettingCommandValidator : AbstractValidator<UpdateVatTaxSettingCommand>
{
    private readonly IRepository<LedgerAccount> _accounts;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateVatTaxSettingCommandValidator"/> class.
    /// </summary>
    /// <param name="accounts">The account repository.</param>
    public UpdateVatTaxSettingCommandValidator(IRepository<LedgerAccount> accounts)
    {
        _accounts = accounts;

        OneOf(c => c.Periodicity, "periodicity", VatPeriodicities.All);
        OneOf(c => c.Regime, "regime", VatPeriodicities.Regimes);
        OneOf(c => c.MwstBasis, "mwst_basis", VatPeriodicities.Bases);
        Range(c => c.SssRate1, "sss_rate_1", 0m, VatTaxSetting.MaxFlatRate);
        Range(c => c.SssRate2, "sss_rate_2", 0m, VatTaxSetting.MaxFlatRate);
        Range(c => c.LipeProrataPercent, "lipe_prorata_percent", 0m, 100m);
        _ = When(c => c.LipeAdvanceAmount.Value is not null, () =>
            RuleFor(c => c.LipeAdvanceAmount.Value)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The lipe advance amount field must be at least 0.")
                .OverridePropertyName("lipe_advance_amount"));
        _ = When(c => c.CarryOverBelowMinimum.HasValue && c.CarryOverBelowMinimum.Value is null, () =>
            RuleFor(c => c.CarryOverBelowMinimum.Value)
                .Must(_ => false)
                .WithMessage("The carry over below minimum field must be true or false.")
                .OverridePropertyName("carry_over_below_minimum"));

        Account(c => c.FlatRateAdjustmentAccountId, "flat_rate_adjustment_account_id");
        Account(c => c.AcquisitionTaxAccountId, "acquisition_tax_account_id");
        Account(c => c.SettlementAccountId, "settlement_account_id");
        Account(c => c.InterestExpenseAccountId, "interest_expense_account_id");
        _ = When(c => c.OutputVatAccountIds.Value is not null, () =>
            RuleFor(c => c.OutputVatAccountIds.Value).CustomAsync(ValidateOutputAccountsAsync));
        _ = When(c => c.InputVatAccountIds.Value is not null, () =>
            RuleFor(c => c.InputVatAccountIds.Value).CustomAsync(ValidateInputAccountsAsync));
        _ = When(c => c.FlatTaxRates.Value is not null, () =>
            RuleFor(c => c.FlatTaxRates.Value)
                .Custom((rates, context) => ValidateFlatRates(rates!.Value, context)));

        _ = When(c => c.DeclarantTaxCode.Value is not null, () =>
            RuleFor(c => c.DeclarantTaxCode.Value)
                .Cascade(CascadeMode.Stop)
                .MaximumLength(VatTaxSetting.DeclarantTaxCodeMaxLength)
                .WithMessage($"The declarant tax code field must not be greater than {VatTaxSetting.DeclarantTaxCodeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .Must(code => code.All(char.IsAsciiLetterOrDigit))
                .WithMessage("The declarant tax code field must only contain letters and numbers.")
                .OverridePropertyName("declarant_tax_code"));
        _ = When(c => c.DeclarantRoleCode.Value is not null, () =>
            RuleFor(c => c.DeclarantRoleCode.Value)
                .MaximumLength(VatTaxSetting.DeclarantRoleCodeMaxLength)
                .WithMessage($"The declarant role code field must not be greater than {VatTaxSetting.DeclarantRoleCodeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("declarant_role_code"));
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array and object enumerators are structs whose Dispose is a no-op; they are enumerated to completion.")]
    private static void ValidateFlatRates(JsonElement rates, ValidationContext<UpdateVatTaxSettingCommand> context)
    {
        var entries = new List<(string Key, JsonElement Value)>();
        if (rates.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in rates.EnumerateObject())
            {
                entries.Add((property.Name, property.Value));
            }
        }
        else
        {
            var index = 0;
            foreach (var item in rates.EnumerateArray())
            {
                entries.Add((index.ToString(CultureInfo.InvariantCulture), item));
                index++;
            }
        }

        foreach (var (key, value) in entries)
        {
            var name = "flat_tax_rates." + key;
            var text = value.ValueKind is JsonValueKind.Number or JsonValueKind.String ? value.ToString().Trim() : null;
            if (text is null || !decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            {
                context.AddFailure(name, $"The {name} field must be a number.");
            }
            else if (parsed is < 0m or > VatTaxSetting.MaxFlatRate)
            {
                context.AddFailure(name, $"The {name} field must be between 0 and 20.");
            }
        }
    }

    private void OneOf(Func<UpdateVatTaxSettingCommand, Optional<string?>> accessor, string name, IReadOnlyList<string> allowed)
    {
        _ = When(c => accessor(c).Value is not null, () =>
            RuleFor(c => accessor(c).Value)
                .Must(value => allowed.Contains(value, StringComparer.Ordinal))
                .WithMessage($"The selected {name.Replace('_', ' ')} is invalid.")
                .OverridePropertyName(name));
    }

    private void Range(Func<UpdateVatTaxSettingCommand, Optional<decimal?>> accessor, string name, decimal min, decimal max)
    {
        var label = name.Replace('_', ' ');
        _ = When(c => accessor(c).Value is not null, () =>
            RuleFor(c => accessor(c).Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(min)
                .WithMessage($"The {label} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.")
                .LessThanOrEqualTo(max)
                .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)}.")
                .OverridePropertyName(name));
    }

    private void Account(Func<UpdateVatTaxSettingCommand, Optional<Guid?>> accessor, string name)
    {
        _ = When(c => accessor(c).Value is not null, () =>
            RuleFor(c => accessor(c).Value)
                .MustAsync((id, token) => _accounts.AnyAsync(a => a.Id == id, token))
                .WithMessage($"The selected {name.Replace('_', ' ')} is invalid.")
                .OverridePropertyName(name));
    }

    private Task ValidateOutputAccountsAsync(IReadOnlyList<string>? ids, ValidationContext<UpdateVatTaxSettingCommand> context, CancellationToken cancellationToken) =>
        ValidateAccountListAsync(ids!, "output_vat_account_ids", context, cancellationToken);

    private Task ValidateInputAccountsAsync(IReadOnlyList<string>? ids, ValidationContext<UpdateVatTaxSettingCommand> context, CancellationToken cancellationToken) =>
        ValidateAccountListAsync(ids!, "input_vat_account_ids", context, cancellationToken);

    private async Task ValidateAccountListAsync(IReadOnlyList<string> ids, string name, ValidationContext<UpdateVatTaxSettingCommand> context, CancellationToken cancellationToken)
    {
        for (var index = 0; index < ids.Count; index++)
        {
            var key = name + "." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParseExact(ids[index], "D", out var id))
            {
                context.AddFailure(key, $"The {key} field must be a valid UUID.");
            }
            else if (!await _accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key, $"The selected {key} is invalid.");
            }
        }
    }
}
