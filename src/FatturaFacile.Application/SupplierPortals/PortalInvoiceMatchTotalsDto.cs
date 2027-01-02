// <copyright file="PortalInvoiceMatchTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The totals of the three-way match.</summary>
/// <param name="OrderedValue">Ordered.</param>
/// <param name="ReceivedValue">Received.</param>
/// <param name="InvoiceNet">Invoiced.</param>
/// <param name="VarianceAmount">Difference.</param>
/// <param name="VariancePercentage">Difference in percent.</param>
public sealed record PortalInvoiceMatchTotalsDto(string OrderedValue, string ReceivedValue, string InvoiceNet, string VarianceAmount, string VariancePercentage);
