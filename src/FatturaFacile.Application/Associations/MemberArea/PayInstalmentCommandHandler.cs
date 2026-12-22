// <copyright file="PayInstalmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="PayInstalmentCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="instalments">The fee instalment repository.</param>
/// <param name="assignments">The fee assignment repository.</param>
/// <param name="paymentLinks">The payment link repository.</param>
/// <param name="options">The association options.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayInstalmentCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationPaymentLink> paymentLinks,
    IOptions<AssociationOptions> options,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PayInstalmentCommand, PayInstalmentResultDto>
{
    private const string LocalProvider = "local";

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

        if (string.Equals(instalment.Status, AssociationFeeInstalment.PaidStatus, StringComparison.Ordinal)
            || string.Equals(instalment.Status, AssociationFeeInstalment.CancelledStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.instalment_closed", "This fee instalment is already closed.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = now.AddHours(options.Value.PaymentLinkHours);
        var amount = instalment.Outstanding;

        var link = new AssociationPaymentLink
        {
            FeeInstalmentId = instalment.Id,
            Provider = LocalProvider,
            Amount = amount,
            Status = AssociationPaymentLink.PendingStatus,
            ExpiresAt = expiresAt,
        };
        link.ProviderReference = $"local_{link.Id:N}";

        await paymentLinks.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new PayInstalmentResultDto($"/local-payment/{link.Id:D}", link.Amount, link.ExpiresAt);
    }
}
