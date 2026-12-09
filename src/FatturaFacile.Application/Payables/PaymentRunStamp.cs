// <copyright file="PaymentRunStamp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// What every payment of a run carries.
/// </summary>
/// <param name="PaidAt">The execution date.</param>
/// <param name="RunNumber">The number of the run, used as payment reference.</param>
/// <param name="Iban">The IBAN of the bank account of the run, if any.</param>
public sealed record PaymentRunStamp(DateOnly PaidAt, string RunNumber, string? Iban);
