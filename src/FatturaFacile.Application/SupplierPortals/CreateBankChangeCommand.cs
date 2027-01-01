// <copyright file="CreateBankChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The staff enters a bank detail change.</summary>
/// <param name="Input">The data.</param>
public sealed record CreateBankChangeCommand(SupplierBankChangeInput Input) : IRequest<SupplierBankChangeDto>;
