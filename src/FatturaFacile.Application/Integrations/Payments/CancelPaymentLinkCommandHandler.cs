// <copyright file="CancelPaymentLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="CancelPaymentLinkCommand"/>.</summary>
/// <param name="links">The links.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CancelPaymentLinkCommandHandler(IRepository<PortalPaymentLink> links, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CancelPaymentLinkCommand, PaymentLinkDto>
{
    /// <inheritdoc/>
    public Task<PaymentLinkDto> Handle(CancelPaymentLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentLinkDto> HandleCoreAsync(CancelPaymentLinkCommand request, CancellationToken cancellationToken)
    {
        var link = await links.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PaymentErrors.LinkNotFound();
        if (!string.Equals(link.Status, PortalPaymentLink.OpenStatus, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField("status", "Only an open payment link can be cancelled.");
        }

        link.Cancel();
        links.Update(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PaymentLinkDto>(link);
    }
}
