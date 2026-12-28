// <copyright file="DryRunMigrationJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="DryRunMigrationJobCommand"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="dryRun">The validation.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DryRunMigrationJobCommandHandler(MigrationJobStore store, MigrationDryRunService dryRun, IMapper mapper) : IRequestHandler<DryRunMigrationJobCommand, MigrationDryRunDto>
{
    /// <inheritdoc/>
    public Task<MigrationDryRunDto> Handle(DryRunMigrationJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationDryRunDto> HandleCoreAsync(DryRunMigrationJobCommand request, CancellationToken cancellationToken)
    {
        var job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        MigrationJobStore.EnsureOpen(job);
        store.EnsureCompany(job);
        var summary = await dryRun.RunAsync(job, cancellationToken).ConfigureAwait(false);
        return new MigrationDryRunDto(mapper.Map<MigrationJobDto>(job), summary);
    }
}
