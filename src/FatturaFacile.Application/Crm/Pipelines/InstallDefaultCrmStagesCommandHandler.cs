// <copyright file="InstallDefaultCrmStagesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="InstallDefaultCrmStagesCommand"/>.</summary>
/// <param name="setup">The setup.</param>
/// <param name="stages">The stages.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InstallDefaultCrmStagesCommandHandler(
    CrmPipelineSetup setup,
    IRepository<CrmPipelineStage> stages,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<InstallDefaultCrmStagesCommand, CrmStageInstallDto>
{
    /// <inheritdoc/>
    public Task<CrmStageInstallDto> Handle(InstallDefaultCrmStagesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CrmStageInstallDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var pipeline = await setup.EnsureDefaultAsync(cancellationToken).ConfigureAwait(false);
        var created = await setup.InstallStagesAsync(pipeline.Id, string.Empty, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var all = await stages.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return new CrmStageInstallDto
        {
            Created = created,
            Data = [.. all.OrderBy(s => s.Sequence).ThenBy(s => s.Code, StringComparer.Ordinal).Select(s => CrmPipelinePresenter.Stage(mapper, s))],
        };
    }
}
