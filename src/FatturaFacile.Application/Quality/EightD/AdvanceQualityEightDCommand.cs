// <copyright file="AdvanceQualityEightDCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Moves to the next discipline once the current one is complete.</summary>
/// <param name="Id">The investigation.</param>
public sealed record AdvanceQualityEightDCommand(Guid Id) : ICommand<QualityEightDDto>, ITransactionalRequest;
