// <copyright file="LinkEbillCustomerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// Handles <see cref="LinkEbillCustomerCommand"/>; the directory is always asked again.
/// </summary>
/// <param name="customers">The customer directory.</param>
/// <param name="directory">The participant directory.</param>
public sealed class LinkEbillCustomerCommandHandler(EbillCustomerDirectory customers, ParticipantDirectory directory)
    : IRequestHandler<LinkEbillCustomerCommand, EbillCustomerLinkDto>
{
    /// <inheritdoc />
    public Task<EbillCustomerLinkDto> Handle(LinkEbillCustomerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillCustomerLinkDto> HandleCoreAsync(LinkEbillCustomerCommand request, CancellationToken cancellationToken)
    {
        var contact = await customers.RequireAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var criteria = ParticipantLookupCriteria.Create(EbillLookupTypes.ParticipantId, request.ParticipantId ?? string.Empty)!;
        ParticipantRecord? record;
        try
        {
            record = await directory.LookupAsync(criteria, forceRefresh: true, cancellationToken).ConfigureAwait(false);
        }
        catch (EbillGatewayException exception)
        {
            throw EbillGatewayFailures.ToUpstream(exception);
        }

        if (record is null)
        {
            throw new EntityNotFoundException(EbillErrors.ParticipantNotFound, "The participant is not in the eBill directory.", parameters: null);
        }

        await customers.LinkAsync(contact, record, cancellationToken).ConfigureAwait(false);
        return new EbillCustomerLinkDto(EbillCustomerDto.From(contact));
    }
}
