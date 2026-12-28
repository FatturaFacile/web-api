// <copyright file="GetFiscalDeviceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Shows a fiscal device.</summary>
/// <param name="Id">The device.</param>
public sealed record GetFiscalDeviceQuery(Guid Id) : IRequest<FiscalDeviceDto>;
