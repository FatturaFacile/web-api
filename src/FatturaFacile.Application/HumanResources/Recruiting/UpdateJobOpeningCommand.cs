// <copyright file="UpdateJobOpeningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Changes the fields of a job opening that were sent.</summary>
/// <param name="Id">The opening.</param>
/// <param name="Input">The fields to change.</param>
public sealed record UpdateJobOpeningCommand(Guid Id, JobOpeningInput Input) : ICommand<JobOpeningDto>, ITransactionalRequest;
