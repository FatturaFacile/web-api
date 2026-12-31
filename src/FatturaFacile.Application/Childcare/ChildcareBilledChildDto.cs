// <copyright file="ChildcareBilledChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A child billed by a run.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="NetAmount">The fees after the subsidy, without tax.</param>
/// <param name="InvoiceId">The invoice, or null when there is nothing to pay.</param>
public sealed record ChildcareBilledChildDto(Guid ChildId, string ReferenceCode, decimal NetAmount, Guid? InvoiceId);
