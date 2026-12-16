// <copyright file="UpdateJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Changes a job: the code, the name and the status are always sent, the other fields only when they change.</summary>
public sealed record UpdateJobCommand : JobFields, ICommand<JobDto>, ITransactionalRequest
{
    /// <summary>Gets the job.</summary>
    public Guid Id { get; init; }
}
