// <copyright file="CreateJobOpeningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Creates a job opening as a draft.</summary>
/// <param name="Input">The fields of the opening.</param>
public sealed record CreateJobOpeningCommand(JobOpeningInput Input) : ICommand<JobOpeningDto>, ITransactionalRequest;
