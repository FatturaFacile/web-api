// <copyright file="GetVendorAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Reads the vendor aging of the accounting API (Laravel "Accounting\VendorAgingController", module "ledger"). It is the aging of the
/// open supplier invoices of the payables module under the accounting route.
/// </summary>
/// <param name="AsOfDate">The report day (today when absent).</param>
/// <param name="SupplierId">The supplier the report is restricted to; it must be a contact of the tenant.</param>
public sealed record GetVendorAgingQuery(DateOnly? AsOfDate, Guid? SupplierId) : IQuery<PayablesAgingDto>;
