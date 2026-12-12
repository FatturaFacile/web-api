// <copyright file="EffectDetailRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The rules of the details of an effect (Laravel "RegisterEffectRequest" and "UpdateEffectRequest").</summary>
public static partial class EffectDetailRules
{
    private const decimal MaxStamp = 9_999_999m;

    [GeneratedRegex(@"^\d{5}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BankCode { get; }

    [GeneratedRegex(@"^\d{3,5}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissCode { get; }

    [GeneratedRegex("^[A-Za-z]{6}[A-Za-z0-9]{2}(?:[A-Za-z0-9]{3})?$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BicCode { get; }

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IEffectDetailsBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "payment_place", body.PaymentPlace, Presence.Optional, 120);
        ContractRules.Text(failures, "domicile_bank_name", body.DomicileBankName, Presence.Optional, 120);
        Pattern(failures, "abi", body.Abi, BankCode);
        Pattern(failures, "cab", body.Cab, BankCode);
        ContractRules.Text(failures, "iban", body.Iban, Presence.Optional, 34);
        Pattern(failures, "swiss_iid", body.SwissIid, SwissCode);
        Pattern(failures, "bic", body.Bic, BicCode);
        ContractRules.Text(failures, "drawer_name", body.DrawerName, Presence.Optional, 140);
        ContractRules.Text(failures, "drawee_name", body.DraweeName, Presence.Optional, 140);
        ContractRules.Text(failures, "payee_name", body.PayeeName, Presence.Optional, 140);
        ContractRules.Amount(failures, "stamp_duty_declared", body.StampDutyDeclared, Presence.Optional, 0m, MaxStamp);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
    }

    /// <summary>Checks that the named bank account belongs to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static Task CheckBankAccountAsync(ICollection<ValidationFailure> failures, Optional<Guid?> bankAccountId, IRepository<BankAccount> bankAccounts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(bankAccounts);
        return CheckBankAccountCoreAsync(failures, bankAccountId, bankAccounts, cancellationToken);
    }

    /// <summary>Lays the sent fields over the stored ones.</summary>
    /// <param name="body">The fields sent.</param>
    /// <param name="current">The stored details.</param>
    /// <returns>The new details.</returns>
    public static EffectDetails Merge(IEffectDetailsBody body, EffectDetails current)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(current);
        return new EffectDetails(
            body.PaymentPlace.Or(current.PaymentPlace),
            body.DomicileBankName.Or(current.DomicileBankName),
            body.Abi.Or(current.Abi),
            body.Cab.Or(current.Cab),
            body.Iban.Or(current.Iban),
            body.SwissIid.Or(current.SwissIid),
            body.Bic.Or(current.Bic),
            body.DrawerName.Or(current.DrawerName),
            body.DraweeName.Or(current.DraweeName),
            body.PayeeName.Or(current.PayeeName),
            body.ValueDays.Or(current.ValueDays) ?? 0,
            body.BankAccountId.Or(current.BankAccountId),
            body.Notes.Or(current.Notes));
    }

    private static async Task CheckBankAccountCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> bankAccountId, IRepository<BankAccount> bankAccounts, CancellationToken cancellationToken)
    {
        if (bankAccountId.Value is { } id && !await bankAccounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "bank_account_id", "The selected bank account id is invalid.");
        }
    }

    private static void Pattern(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Regex format)
    {
        if (value.Value is { } text && !format.IsMatch(text))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }
}
