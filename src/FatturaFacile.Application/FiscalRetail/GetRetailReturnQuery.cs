// <copyright file="GetRetailReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets a return with its lines.</summary>
/// <param name="Id">The record.</param>
public sealed record GetRetailReturnQuery(Guid Id) : IRequest<RetailReturnDto>;
