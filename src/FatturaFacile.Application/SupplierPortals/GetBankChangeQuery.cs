// <copyright file="GetBankChangeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One bank detail change.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetBankChangeQuery(Guid Id) : IRequest<SupplierBankChangeDto>;
