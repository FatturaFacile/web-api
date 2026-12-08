// <copyright file="ItalianVatLipeReconciliationRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The comparison of one settlement with the Erario c/IVA account.
/// </summary>
/// <param name="SettlementId">The settlement.</param>
/// <param name="Period">The period, as "from/to".</param>
/// <param name="Expected">The amount to pay of the settlement.</param>
/// <param name="Ledger">What the account holds, when there is an entry.</param>
/// <param name="Difference">Expected minus ledger.</param>
/// <param name="Status">The outcome.</param>
public sealed record ItalianVatLipeReconciliationRow(Guid SettlementId, string Period, string Expected, string? Ledger, string? Difference, string Status);
