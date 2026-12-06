// <copyright file="PlannedOffset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A credit note offset against an invoice in a planned run.
/// </summary>
/// <param name="DebitItemId">The invoice.</param>
/// <param name="CreditItemId">The credit note.</param>
/// <param name="Amount">The amount offset.</param>
public sealed record PlannedOffset(Guid DebitItemId, Guid CreditItemId, decimal Amount);
