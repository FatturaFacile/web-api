// <copyright file="DeleteReasonCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="DeleteReasonCodeCommand"/> (Laravel "ReturnsSettingsService::deleteReason"): a code used by a return is
/// deactivated, an unused one is removed.
/// </summary>
/// <param name="reasons">The reason codes.</param>
/// <param name="usages">What tells whether a return uses a code.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteReasonCodeCommandHandler(
    IRepository<ReturnReasonCode> reasons,
    IEnumerable<IReasonCodeUsage> usages,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteReasonCodeCommand, DeleteReasonCodeResult>
{
    /// <inheritdoc/>
    public Task<DeleteReasonCodeResult> Handle(DeleteReasonCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DeleteReasonCodeResult> HandleCoreAsync(DeleteReasonCodeCommand command, CancellationToken cancellationToken)
    {
        var reason = await reasons.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Reason();
        var inUse = false;
        foreach (var usage in usages)
        {
            if (await usage.IsInUseAsync(reason.Code, cancellationToken).ConfigureAwait(false))
            {
                inUse = true;
                break;
            }
        }

        if (inUse)
        {
            reason.Deactivate();
            reasons.Update(reason);
        }
        else
        {
            reasons.Remove(reason);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DeleteReasonCodeResult(!inUse);
    }
}
