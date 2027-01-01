// <copyright file="RecordCrmConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>Handles <see cref="RecordCrmConsentCommand"/>.</summary>
/// <param name="consents">The register.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="leads">The leads.</param>
/// <param name="references">The references.</param>
public sealed class RecordCrmConsentCommandHandler(
    CrmConsentService consents,
    IRepository<Contact> contacts,
    IRepository<CrmLead> leads,
    CrmReferences references)
    : IRequestHandler<RecordCrmConsentCommand, CrmConsentDto>
{
    /// <inheritdoc/>
    public Task<CrmConsentDto> Handle(RecordCrmConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmConsentDto> HandleCoreAsync(RecordCrmConsentCommand request, CancellationToken cancellationToken)
    {
        string? identifier;
        if (request.ContactId is { } contactId)
        {
            var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("contact_id");
            identifier = contact.Email ?? contact.Phone;
        }
        else
        {
            await references.EnsureLeadAsync(request.LeadId, "lead_id", cancellationToken).ConfigureAwait(false);
            var lead = await leads.GetByIdAsync(request.LeadId!.Value, cancellationToken).ConfigureAwait(false);
            identifier = lead?.Email ?? lead?.Phone;
        }

        var consent = new CrmConsentDto(
            Guid.Empty,
            request.ContactId,
            request.LeadId,
            request.Channel!,
            request.Purpose!,
            request.Status!,
            request.Source!,
            request.CapturedAt ?? default,
            request.Evidence,
            RecordedByUserId: null,
            CreatedAt: null);
        return await consents.RecordAsync(consent, identifier, request.IpAddress, cancellationToken).ConfigureAwait(false);
    }
}
