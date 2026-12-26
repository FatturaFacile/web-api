// <copyright file="GetMigrationJobQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Gets one job.</summary>
/// <param name="Id">The job.</param>
public sealed record GetMigrationJobQuery(Guid Id) : IRequest<MigrationJobDto>;
