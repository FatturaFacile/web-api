// <copyright file="GetJarLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Prints the jar label of a jarring run.
/// </summary>
/// <param name="Id">The jarring run.</param>
public sealed record GetJarLabelQuery(Guid Id) : IRequest<BeekeepingFile>;
