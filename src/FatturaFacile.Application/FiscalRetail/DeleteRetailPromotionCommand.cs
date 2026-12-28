// <copyright file="DeleteRetailPromotionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Removes a promotion from the till.</summary>
/// <param name="Id">The promotion.</param>
public sealed record DeleteRetailPromotionCommand(Guid Id) : IRequest;
