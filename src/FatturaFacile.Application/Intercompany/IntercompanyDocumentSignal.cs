// <copyright file="IntercompanyDocumentSignal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A sales document that was posted or settled.
/// </summary>
/// <param name="TenantId">The issuing entity.</param>
/// <param name="InvoiceId">The document.</param>
/// <param name="IsPayment">Whether it was settled rather than posted.</param>
public sealed record IntercompanyDocumentSignal(Guid TenantId, Guid InvoiceId, bool IsPayment);
