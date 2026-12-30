// <copyright file="ListFiscalClosuresQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The daily closures, newest first, with the figures of the whole filtered selection.</summary>
/// <param name="FiscalDeviceId">The device.</param>
/// <param name="TransmissionStatus">The transmission state.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListFiscalClosuresQuery(Guid? FiscalDeviceId, string? TransmissionStatus, DateOnly? From, DateOnly? To, int? Page, int? PerPage) : IRequest<FiscalClosurePageDto>;
