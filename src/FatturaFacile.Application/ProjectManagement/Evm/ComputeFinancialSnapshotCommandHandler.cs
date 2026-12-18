// <copyright file="ComputeFinancialSnapshotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Handles <see cref="ComputeFinancialSnapshotCommand"/>.</summary>
/// <param name="book">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="snapshots">The snapshot computation.</param>
public sealed class ComputeFinancialSnapshotCommandHandler(ProjectBook book, PrjAccess access, FinancialSnapshots snapshots)
    : IRequestHandler<ComputeFinancialSnapshotCommand, FinancialSnapshotDto>
{
    /// <inheritdoc/>
    public Task<FinancialSnapshotDto> Handle(ComputeFinancialSnapshotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialSnapshotDto> HandleCoreAsync(ComputeFinancialSnapshotCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var snapshot = await snapshots.ComputeAsync(project, "manual", request.AsOf.Value, cancellationToken).ConfigureAwait(false);
        return FinancialSnapshotDto.From(snapshot);
    }
}
