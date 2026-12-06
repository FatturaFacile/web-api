// <copyright file="DocumentFlowScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The documents that belong to one flow.
/// </summary>
/// <param name="Requisitions">The purchase requisitions.</param>
/// <param name="Rfqs">The requests for quotation.</param>
/// <param name="Orders">The purchase orders.</param>
/// <param name="Invoices">The supplier invoices.</param>
public sealed record DocumentFlowScope(IReadOnlyList<Guid> Requisitions, IReadOnlyList<Guid> Rfqs, IReadOnlyList<Guid> Orders, IReadOnlyList<Guid> Invoices);
