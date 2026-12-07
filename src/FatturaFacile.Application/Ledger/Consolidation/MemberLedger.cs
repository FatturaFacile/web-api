// <copyright file="MemberLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The figures of a member company that a consolidation run reads: its accounting currency and the balance of its accounts.
/// </summary>
/// <param name="Currency">The accounting currency of the member.</param>
/// <param name="Accounts">The accounts with a balance, by account code.</param>
public sealed record MemberLedger(string Currency, IReadOnlyList<MemberAccountBalance> Accounts);
