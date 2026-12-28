// <copyright file="GetFiscalClosureXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The Z report file of a closure.</summary>
/// <param name="Id">The closure.</param>
public sealed record GetFiscalClosureXmlQuery(Guid Id) : IRequest<FiscalClosureXmlDto>;
