// <copyright file="SaveCrmLossReasonCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="SaveCrmLossReasonCommand"/>.</summary>
/// <param name="reasons">The reasons.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCrmLossReasonCommandHandler(
    IRepository<CrmLossReason> reasons,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveCrmLossReasonCommand, CrmLossReasonDto>
{
    /// <inheritdoc/>
    public Task<CrmLossReasonDto> Handle(SaveCrmLossReasonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLossReasonDto> HandleCoreAsync(SaveCrmLossReasonCommand request, CancellationToken cancellationToken)
    {
        CrmLossReason reason;
        if (request.Id is { } id)
        {
            reason = await reasons.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmLossReason), id);
            reasons.Update(reason);
        }
        else
        {
            var code = request.Code.Value!;
            if (await reasons.AnyAsync(r => r.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            reason = new CrmLossReason { Code = code };
            await reasons.AddAsync(reason, cancellationToken).ConfigureAwait(false);
        }

        reason.Name = request.Name.Value ?? reason.Name;
        reason.Translations = request.Translations.HasValue ? CrmText.Json(request.Translations.Value) : reason.Translations;
        reason.RequiresCompetitor = request.RequiresCompetitor.Value ?? reason.RequiresCompetitor;
        reason.Sequence = request.Sequence.Value ?? reason.Sequence;
        reason.IsActive = request.IsActive.Value ?? reason.IsActive;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmPipelinePresenter.LossReason(mapper, reason);
    }
}
