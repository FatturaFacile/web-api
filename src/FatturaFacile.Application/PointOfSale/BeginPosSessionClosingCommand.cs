// <copyright file="BeginPosSessionClosingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Starts the blind closure of a shift: no more movements, the expected cash stays hidden.</summary>
/// <param name="Id">The shift.</param>
public sealed record BeginPosSessionClosingCommand(Guid Id) : IRequest<PosSessionDto>;
