// <copyright file="PlannedExclusion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A due invoice left out of a planned run.
/// </summary>
/// <param name="OpenItemId">The open item.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Reason">Why it was left out ("disputed", "administrative_block", "invoice_not_approved", "missing_iban", ...).</param>
public sealed record PlannedExclusion(Guid OpenItemId, string DocumentNumber, Guid SupplierId, string Reason);
