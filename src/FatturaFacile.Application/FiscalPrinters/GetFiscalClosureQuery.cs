// <copyright file="GetFiscalClosureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>One daily closure.</summary>
/// <param name="Id">The closure.</param>
public sealed record GetFiscalClosureQuery(Guid Id) : IRequest<FiscalClosureDto>;
