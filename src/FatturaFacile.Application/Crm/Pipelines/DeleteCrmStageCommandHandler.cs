// <copyright file="DeleteCrmStageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="DeleteCrmStageCommand"/>.</summary>
/// <param name="stages">The stages.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmStageCommandHandler(
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmOpportunity> opportunities,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmStageCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmStageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmStageCommand request, CancellationToken cancellationToken)
    {
        var stage = await stages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPipelineStage), request.Id);
        if (await opportunities.AnyAsync(o => o.StageId == stage.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException("crm_stage_in_use", "The stage is used by opportunities: deactivate it instead.");
        }

        stages.Remove(stage);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
