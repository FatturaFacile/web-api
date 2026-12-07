// <copyright file="ListUs1099SupplierPaymentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Lists the supplier payments that are not reported on a 1099 yet, the latest first and at most 500, optionally of one calendar
/// year (Laravel "Us1099Controller@supplierPayments").
/// </summary>
/// <param name="Year">The calendar year to keep, or <see langword="null"/>.</param>
public sealed record ListUs1099SupplierPaymentsQuery(int? Year = null) : IQuery<IReadOnlyList<Us1099SupplierPaymentDto>>;
