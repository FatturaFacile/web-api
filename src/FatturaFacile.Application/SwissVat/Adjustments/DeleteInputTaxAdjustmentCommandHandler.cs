// <copyright file="DeleteInputTaxAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Handles <see cref="DeleteInputTaxAdjustmentCommand"/>: only a draft can be deleted (an approved adjustment is refused with 422).
/// </summary>
/// <param name="adjustments">The adjustment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInputTaxAdjustmentCommandHandler(IRepository<SwissVatInputTaxAdjustment> adjustments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInputTaxAdjustmentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteInputTaxAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteInputTaxAdjustmentCommand command, CancellationToken cancellationToken)
    {
        var adjustment = await adjustments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.AdjustmentMissing();
        if (!adjustment.IsDraft)
        {
            throw SwissVatRefusals.Locked();
        }

        adjustments.Remove(adjustment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
