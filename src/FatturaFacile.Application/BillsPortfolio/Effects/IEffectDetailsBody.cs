// <copyright file="IEffectDetailsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The fields of the registration and of the change of an effect that do not touch the accounting.</summary>
public interface IEffectDetailsBody
{
    /// <summary>Gets the place of payment.</summary>
    public Optional<string?> PaymentPlace { get; }

    /// <summary>Gets the domicile bank.</summary>
    public Optional<string?> DomicileBankName { get; }

    /// <summary>Gets the Italian bank code.</summary>
    public Optional<string?> Abi { get; }

    /// <summary>Gets the Italian branch code.</summary>
    public Optional<string?> Cab { get; }

    /// <summary>Gets the IBAN.</summary>
    public Optional<string?> Iban { get; }

    /// <summary>Gets the Swiss clearing number.</summary>
    public Optional<string?> SwissIid { get; }

    /// <summary>Gets the BIC.</summary>
    public Optional<string?> Bic { get; }

    /// <summary>Gets the drawer.</summary>
    public Optional<string?> DrawerName { get; }

    /// <summary>Gets the drawee.</summary>
    public Optional<string?> DraweeName { get; }

    /// <summary>Gets the payee.</summary>
    public Optional<string?> PayeeName { get; }

    /// <summary>Gets the declared stamp duty.</summary>
    public Optional<decimal?> StampDutyDeclared { get; }

    /// <summary>Gets the value days.</summary>
    public Optional<int?> ValueDays { get; }

    /// <summary>Gets the company bank account.</summary>
    public Optional<Guid?> BankAccountId { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
