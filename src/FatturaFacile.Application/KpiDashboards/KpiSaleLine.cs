// <copyright file="KpiSaleLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A sales invoice line with signed revenue and cost in the accounting currency.</summary>
/// <param name="InvoiceId">The invoice id.</param>
/// <param name="Date">The date.</param>
/// <param name="ContactId">The contact id.</param>
/// <param name="ProductId">The product id.</param>
/// <param name="Revenue">The revenue.</param>
/// <param name="Cost">The cost.</param>
public sealed record KpiSaleLine(Guid InvoiceId, DateOnly Date, Guid ContactId, Guid? ProductId, decimal Revenue, decimal Cost);
