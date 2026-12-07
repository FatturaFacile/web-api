// <copyright file="EnasarcoAgentCommission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// The commissions an agent invoiced to the principal in a quarter.
/// </summary>
/// <param name="ContactId">The agent (the supplier of the invoices).</param>
/// <param name="Documents">The number of invoices.</param>
/// <param name="Commissions">The commissions: the net amount of the invoices, less the credit notes.</param>
public sealed record EnasarcoAgentCommission(Guid ContactId, int Documents, decimal Commissions);
