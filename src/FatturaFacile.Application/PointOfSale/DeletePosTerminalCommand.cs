// <copyright file="DeletePosTerminalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Deletes a till that no shift holds.</summary>
/// <param name="Id">The till.</param>
public sealed record DeletePosTerminalCommand(Guid Id) : IRequest<bool>;
