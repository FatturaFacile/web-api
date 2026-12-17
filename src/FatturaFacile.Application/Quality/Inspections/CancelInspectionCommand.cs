// <copyright file="CancelInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Cancels an open inspection.</summary>
/// <param name="Id">The inspection.</param>
public sealed record CancelInspectionCommand(Guid Id) : ICommand<InspectionDto>, ITransactionalRequest;
