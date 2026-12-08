// <copyright file="ItalianFiscalEnasarco.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The ENASARCO contribution resolved for one invoice.
/// </summary>
/// <param name="Rate">The rate withheld from the agent, in percent.</param>
/// <param name="AnnualMaximumCommission">The annual commission ceiling.</param>
/// <param name="YtdCommissions">The commissions already invoiced in the year.</param>
/// <param name="Reason">The reason.</param>
/// <param name="AnnualMinimumContribution">The annual minimum contribution.</param>
/// <param name="YtdContribution">The contributions already withheld in the year.</param>
public sealed record ItalianFiscalEnasarco(
    decimal Rate,
    decimal AnnualMaximumCommission,
    decimal YtdCommissions = 0m,
    string Reason = ItalianFiscalCatalog.DefaultEnasarcoReason,
    decimal AnnualMinimumContribution = 0m,
    decimal YtdContribution = 0m);
