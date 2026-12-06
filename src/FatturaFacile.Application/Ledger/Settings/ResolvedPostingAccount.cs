// <copyright file="ResolvedPostingAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// The account that serves a posting role.
/// </summary>
/// <param name="Account">The account, or <see langword="null"/> when none serves the role.</param>
/// <param name="Source">Where the choice comes from: "settings" or "preferences".</param>
public sealed record ResolvedPostingAccount(LedgerAccount? Account, string? Source);
