// <copyright file="PatchMigrationStagingRowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Corrects values of a staged row.</summary>
/// <param name="Id">The job.</param>
/// <param name="RowId">The row.</param>
/// <param name="Values">The new values by field.</param>
public sealed record PatchMigrationStagingRowCommand(Guid Id, Guid RowId, IReadOnlyDictionary<string, string?>? Values) : IRequest<MigrationStagingRowDto>, ITransactionalRequest;
