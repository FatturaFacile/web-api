// <copyright file="UpdateLineCompetenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Sets or clears the economic competence period of a line of a received document ("PUT
/// /api/v1/purchases/supplier-invoices/{id}/lines/{lineId}/competence"). A missing date clears the period.
/// </summary>
/// <param name="InvoiceId">The document identifier.</param>
/// <param name="LineId">The line identifier.</param>
/// <param name="StartDate">The first day of the period, or <see langword="null"/>.</param>
/// <param name="EndDate">The last day of the period, or <see langword="null"/>.</param>
public sealed record UpdateLineCompetenceCommand(Guid InvoiceId, Guid LineId, DateOnly? StartDate, DateOnly? EndDate) : ICommand<PassiveInvoiceLineDto>, ITransactionalRequest;
