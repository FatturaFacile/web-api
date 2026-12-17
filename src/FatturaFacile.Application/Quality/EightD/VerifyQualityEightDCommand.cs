// <copyright file="VerifyQualityEightDCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>The D8 effectiveness verification: effective signs off and closes, not effective reopens the investigation.</summary>
/// <param name="Id">The investigation.</param>
/// <param name="Outcome">effective or not_effective.</param>
/// <param name="Notes">The notes.</param>
public sealed record VerifyQualityEightDCommand(Guid Id, Optional<string?> Outcome, Optional<string?> Notes) : ICommand<QualityEightDDto>, ITransactionalRequest;
