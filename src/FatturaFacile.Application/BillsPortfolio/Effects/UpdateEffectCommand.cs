// <copyright file="UpdateEffectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Changes the details of an effect still in the vault; nothing that changes the accounting.</summary>
public sealed record UpdateEffectCommand : ICommand<EffectDto>, ITransactionalRequest, IEffectDetailsBody
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PaymentPlace { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DomicileBankName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Abi { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Cab { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Iban { get; init; }

    /// <inheritdoc/>
    public Optional<string?> SwissIid { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Bic { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DrawerName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> DraweeName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PayeeName { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> StampDutyDeclared { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ValueDays { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
