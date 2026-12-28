// <copyright file="GetRetailTerminalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets a till.</summary>
/// <param name="Id">The till.</param>
public sealed record GetRetailTerminalQuery(Guid Id) : IRequest<RetailTerminalDto>;
