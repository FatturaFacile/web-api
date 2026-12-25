// <copyright file="CashFlowSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The headline of the cash flow statement.</summary>
/// <param name="Method">The method.</param>
/// <param name="Reconciled">Whether the closing cash equals the balance sheet.</param>
/// <param name="StandardLabel">"OIC 10" or "FER 4".</param>
public sealed record CashFlowSummaryDto(string Method, bool Reconciled, string StandardLabel);
