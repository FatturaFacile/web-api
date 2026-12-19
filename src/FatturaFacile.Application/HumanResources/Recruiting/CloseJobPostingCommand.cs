// <copyright file="CloseJobPostingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Closes a job posting; the applications still in the pipeline get a date they are erased by.</summary>
/// <param name="Id">The posting.</param>
public sealed record CloseJobPostingCommand(Guid Id) : ICommand<JobPostingDto>, ITransactionalRequest;
