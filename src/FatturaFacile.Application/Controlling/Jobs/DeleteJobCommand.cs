// <copyright file="DeleteJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Deletes a job.</summary>
/// <param name="Id">The job.</param>
public sealed record DeleteJobCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
