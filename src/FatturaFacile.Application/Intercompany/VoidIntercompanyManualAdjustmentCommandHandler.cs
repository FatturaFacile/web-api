// <copyright file="VoidIntercompanyManualAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="VoidIntercompanyManualAdjustmentCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="workflows">The run workflow.</param>
/// <param name="adjustments">The manual adjustments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class VoidIntercompanyManualAdjustmentCommandHandler(
    IntercompanyRunAccess access,
    IntercompanyRunWorkflows workflows,
    IRepository<IntercompanyManualAdjustment> adjustments,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<VoidIntercompanyManualAdjustmentCommand, IntercompanyManualAdjustmentDto>
{
    /// <inheritdoc />
    public Task<IntercompanyManualAdjustmentDto> Handle(VoidIntercompanyManualAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyManualAdjustmentDto> HandleCoreAsync(VoidIntercompanyManualAdjustmentCommand request, CancellationToken cancellationToken)
    {
        var adjustment = await adjustments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var (run, _) = await access.GetAsync(adjustment.RunId, cancellationToken).ConfigureAwait(false);
        await workflows.EnsureEditableAsync(run, cancellationToken).ConfigureAwait(false);
        if (string.Equals(adjustment.Status, IntercompanyVocabulary.Voided, StringComparison.Ordinal))
        {
            throw IntercompanyErrors.AdjustmentVoid();
        }

        adjustment.Status = IntercompanyVocabulary.Voided;
        adjustments.Update(adjustment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntercompanyManualAdjustmentDto>(adjustment);
    }
}
