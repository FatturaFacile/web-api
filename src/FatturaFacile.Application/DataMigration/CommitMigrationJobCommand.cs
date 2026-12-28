// <copyright file="CommitMigrationJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Imports every row in one transaction: all or nothing.</summary>
/// <param name="Id">The job.</param>
public sealed record CommitMigrationJobCommand(Guid Id) : IRequest<MigrationCommitDto>, ITransactionalRequest;
