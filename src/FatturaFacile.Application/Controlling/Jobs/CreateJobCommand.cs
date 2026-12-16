// <copyright file="CreateJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Creates a job.</summary>
public sealed record CreateJobCommand : JobFields, ICommand<JobDto>, ITransactionalRequest;
