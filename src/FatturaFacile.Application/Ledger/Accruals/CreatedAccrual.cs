// <copyright file="CreatedAccrual.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An accrual that was just posted, with its entry.
/// </summary>
/// <param name="Accrual">The accrual.</param>
/// <param name="Entry">The entry of the accrual.</param>
public sealed record CreatedAccrual(Accrual Accrual, JournalEntry Entry);
