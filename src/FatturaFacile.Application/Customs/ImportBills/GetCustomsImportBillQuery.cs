// <copyright file="GetCustomsImportBillQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Shows an import bill.</summary>
/// <param name="Id">The bill.</param>
public sealed record GetCustomsImportBillQuery(Guid Id) : IRequest<CustomsImportBillDto>;
