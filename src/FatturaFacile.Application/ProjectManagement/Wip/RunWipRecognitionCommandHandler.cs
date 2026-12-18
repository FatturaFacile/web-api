// <copyright file="RunWipRecognitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>
/// Handles <see cref="RunWipRecognitionCommand"/>: the valuation of one project needs the right to manage it; the valuation of all of them,
/// or of one named in the body, needs a manager of the company.
/// </summary>
/// <param name="projectBook">The projects.</param>
/// <param name="projects">The project records.</param>
/// <param name="access">The management rights.</param>
/// <param name="runner">The valuation runner.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunWipRecognitionCommandHandler(ProjectBook projectBook, IRepository<PrjProject> projects, PrjAccess access, WipRunner runner, IMapper mapper)
    : IRequestHandler<RunWipRecognitionCommand, WipResultDto>
{
    /// <inheritdoc/>
    public Task<WipResultDto> Handle(RunWipRecognitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WipResultDto> HandleCoreAsync(RunWipRecognitionCommand request, CancellationToken cancellationToken)
    {
        var periodEnd = request.PeriodEndDate.Value!.Value;
        if (request.ProjectId is not { } id)
        {
            await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
            var batch = await runner.RunBatchAsync(periodEnd, request.ValuationMethod.Value, cancellationToken).ConfigureAwait(false);
            return Describe(batch.Runs, batch.Skipped);
        }

        if (request.ProjectInBody)
        {
            await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        var project = request.ProjectInBody
            ? await projects.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RecognitionErrors.WipProjectInvalid()
            : await projectBook.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var outcome = await runner.RunAsync(project, periodEnd, request.ValuationMethod.Value, cancellationToken).ConfigureAwait(false);
        return Describe([outcome], skipped: []);
    }

    private WipResultDto Describe(IReadOnlyList<WipOutcome> runs, IReadOnlyList<WipSkipped> skipped) => new()
    {
        Runs = [.. runs.Select(r => mapper.Map<WipRunOutcomeDto>(r.Run) with { Replayed = r.Replayed })],
        Skipped = [.. skipped.Select(s => new WipSkippedDto { ProjectId = s.ProjectId, Reason = s.Reason })],
    };
}
