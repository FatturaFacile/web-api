// <copyright file="RollbackMigrationJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Removes every record a commit created, all or nothing.</summary>
/// <param name="Id">The job.</param>
public sealed record RollbackMigrationJobCommand(Guid Id) : IRequest<MigrationRollbackDto>, ITransactionalRequest;
