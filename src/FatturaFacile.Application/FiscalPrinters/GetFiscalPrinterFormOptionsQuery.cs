// <copyright file="GetFiscalPrinterFormOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>What the forms of the module offer.</summary>
public sealed record GetFiscalPrinterFormOptionsQuery : IRequest<FiscalPrinterFormOptionsDto>;
