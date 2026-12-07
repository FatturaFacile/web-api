// <copyright file="GetSwissVatReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Reconciles a return with the VAT accounts of the ledger ("GET /api/v1/swiss-vat/returns/{id}/reconciliation").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetSwissVatReconciliationQuery(Guid Id) : IQuery<SwissVatReconciliationDto>;
