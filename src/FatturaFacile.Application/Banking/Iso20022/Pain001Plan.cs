// <copyright file="Pain001Plan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// The credit transfers that a pain.001 export is going to pay and the account that is debited.
/// </summary>
/// <param name="Debtor">The bank account that is debited.</param>
/// <param name="Currency">The currency of the transfers.</param>
/// <param name="Payments">The credit transfers, in the order of the request.</param>
public sealed record Pain001Plan(BankAccount Debtor, string Currency, IReadOnlyList<Pain001Payment> Payments);
