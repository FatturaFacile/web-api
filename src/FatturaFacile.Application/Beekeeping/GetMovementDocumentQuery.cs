// <copyright file="GetMovementDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Prints the accompanying document of a movement.
/// </summary>
/// <param name="Id">The movement.</param>
public sealed record GetMovementDocumentQuery(Guid Id) : IRequest<BeekeepingFile>;
