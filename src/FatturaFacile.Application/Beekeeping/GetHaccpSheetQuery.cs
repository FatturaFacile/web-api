// <copyright file="GetHaccpSheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Prints the HACCP sheet of an extraction batch.
/// </summary>
/// <param name="Id">The batch.</param>
public sealed record GetHaccpSheetQuery(Guid Id) : IRequest<BeekeepingFile>;
