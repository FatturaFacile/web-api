// <copyright file="GetVatAnnualReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Reconciles the VAT settlements of a year with the ledger (Laravel "TaxSettlementController@annualReconciliation").
/// </summary>
/// <param name="Year">The year; the current year when empty.</param>
public sealed record GetVatAnnualReconciliationQuery(int? Year) : IQuery<VatAnnualReconciliationDto>;
