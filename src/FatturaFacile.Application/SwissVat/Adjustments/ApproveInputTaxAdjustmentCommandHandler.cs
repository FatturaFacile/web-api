// <copyright file="ApproveInputTaxAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Handles <see cref="ApproveInputTaxAdjustmentCommand"/>: only a draft can be approved (an adjustment that is already approved is
/// refused with 422); the approving user is recorded.
/// </summary>
/// <param name="adjustments">The adjustment repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveInputTaxAdjustmentCommandHandler(IRepository<SwissVatInputTaxAdjustment> adjustments, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveInputTaxAdjustmentCommand, SwissVatAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<SwissVatAdjustmentDto> Handle(ApproveInputTaxAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatAdjustmentDto> HandleCoreAsync(ApproveInputTaxAdjustmentCommand command, CancellationToken cancellationToken)
    {
        var adjustment = await adjustments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.AdjustmentMissing();
        if (!adjustment.IsDraft)
        {
            throw SwissVatRefusals.Locked();
        }

        adjustment.Approve(currentUser.UserId);
        adjustments.Update(adjustment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatAdjustmentDto.From(adjustment);
    }
}
