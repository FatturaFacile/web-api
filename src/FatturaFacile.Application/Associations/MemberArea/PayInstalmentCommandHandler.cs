// <copyright file="PayInstalmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="PayInstalmentCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="instalments">The fee instalment repository.</param>
/// <param name="assignments">The fee assignment repository.</param>
/// <param name="opener">Opens the payment link.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayInstalmentCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationFeeAssignment> assignments,
    AssociationPaymentLinkOpener opener,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PayInstalmentCommand, PayInstalmentResultDto>
{
    /// <inheritdoc/>
    public Task<PayInstalmentResultDto> Handle(PayInstalmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayInstalmentResultDto> HandleCoreAsync(PayInstalmentCommand request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        var instalment = await instalments.GetByIdAsync(request.InstalmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee instalment not found.");

        var assignment = await assignments.GetByIdAsync(instalment.FeeAssignmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee assignment not found.");

        _ = access.Subject(assignment.MemberId);

        var link = await opener.OpenAsync(instalment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PayInstalmentResultDto(AssociationPaymentLinkOpener.PathOf(link), link.Amount, link.ExpiresAt);
    }
}
