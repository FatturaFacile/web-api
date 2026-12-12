// <copyright file="SyncOpenBankingConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>
/// Pulls the booked movements of a consented account and stores them as a bank statement. It is not transactional: a failed pull is
/// recorded as such.
/// </summary>
/// <param name="ConsentId">The consent.</param>
public sealed record SyncOpenBankingConsentCommand(Guid ConsentId) : ICommand<OpenBankingSyncRunDto>
{
    /// <summary>Gets the first day, fourteen days before the last one when left out.</summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>Gets the last day, today when left out.</summary>
    public Optional<DateOnly?> To { get; init; }

    /// <summary>Gets a value indicating whether the movements are reconciled right away, <see langword="true"/> when left out.</summary>
    public Optional<bool?> AutoReconcile { get; init; }
}
