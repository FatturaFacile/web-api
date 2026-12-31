// <copyright file="CreateInstalmentPaymentLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Handles <see cref="CreateInstalmentPaymentLinkCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="opener">Opens the link.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateInstalmentPaymentLinkCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeInstalment> instalments,
    AssociationPaymentLinkOpener opener,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateInstalmentPaymentLinkCommand, InstalmentPaymentLinkDto>
{
    /// <inheritdoc/>
    public Task<InstalmentPaymentLinkDto> Handle(CreateInstalmentPaymentLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InstalmentPaymentLinkDto> HandleCoreAsync(CreateInstalmentPaymentLinkCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var instalment = await instalments.GetByIdAsync(request.InstalmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee instalment not found.");
        var link = await opener.OpenAsync(instalment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new InstalmentPaymentLinkDto(AssociationPaymentLinkOpener.PathOf(link), link.ProviderReference, link.Amount, link.ExpiresAt);
    }
}
