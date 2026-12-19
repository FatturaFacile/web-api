// <copyright file="CloseJobOpeningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Closes a job opening as filled or cancelled.</summary>
/// <param name="Id">The opening.</param>
/// <param name="Outcome">The outcome: filled or cancelled.</param>
public sealed record CloseJobOpeningCommand(Guid Id, Optional<string?> Outcome) : ICommand<JobOpeningDto>, ITransactionalRequest;
