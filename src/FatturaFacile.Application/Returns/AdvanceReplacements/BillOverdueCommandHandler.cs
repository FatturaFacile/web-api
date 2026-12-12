// <copyright file="BillOverdueCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Handles <see cref="BillOverdueCommand"/> (Laravel "AdvanceReplacementController::billOverdue", policy "approve"): an approver
/// invoices the penalty of a replacement whose defective unit is late, or of any pending one when forced.
/// </summary>
/// <param name="reader">The advance replacement reader.</param>
/// <param name="biller">The biller of the penalties.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BillOverdueCommandHandler(AdvanceReplacementReader reader, AdvanceReplacementBiller biller, ReturnsApprovalAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<BillOverdueCommand, AdvanceReplacementDto>
{
    /// <inheritdoc/>
    public Task<AdvanceReplacementDto> Handle(BillOverdueCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdvanceReplacementDto> HandleCoreAsync(BillOverdueCommand command, CancellationToken cancellationToken)
    {
        var replacement = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        await biller.BillAsync(replacement, command.Force.Value ?? false, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(replacement, cancellationToken).ConfigureAwait(false);
    }
}
