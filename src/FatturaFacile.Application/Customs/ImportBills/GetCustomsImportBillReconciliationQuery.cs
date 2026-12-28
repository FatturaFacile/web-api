// <copyright file="GetCustomsImportBillReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Compares a bill with the invoice of the customs broker.</summary>
/// <param name="Id">The bill.</param>
public sealed record GetCustomsImportBillReconciliationQuery(Guid Id) : IRequest<CustomsImportBillReconciliationDto>;
