// <copyright file="ListFiscalReceiptsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Lists the fiscal documents, newest first.</summary>
/// <param name="FiscalDeviceId">The device.</param>
/// <param name="DocumentType">The kind.</param>
/// <param name="TransmissionStatus">The state.</param>
/// <param name="From">The first day (UTC).</param>
/// <param name="To">The last day (UTC).</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListFiscalReceiptsQuery(Guid? FiscalDeviceId, string? DocumentType, string? TransmissionStatus, DateOnly? From, DateOnly? To, int? Page, int? PerPage) : IRequest<GridPagedResult<FiscalReceiptDto>>;
