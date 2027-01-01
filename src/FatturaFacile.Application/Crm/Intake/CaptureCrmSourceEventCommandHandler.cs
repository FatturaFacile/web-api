// <copyright file="CaptureCrmSourceEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Handles <see cref="CaptureCrmSourceEventCommand"/>.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="leads">The leads.</param>
/// <param name="recorder">The recorder.</param>
public sealed class CaptureCrmSourceEventCommandHandler(
    CrmIntakeAuthenticator authenticator,
    IRepository<CrmLead> leads,
    CrmLeadEventRecorder recorder)
    : IRequestHandler<CaptureCrmSourceEventCommand, CrmCaptureEventDto>
{
    /// <inheritdoc/>
    public Task<CrmCaptureEventDto> Handle(CaptureCrmSourceEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCaptureEventDto> HandleCoreAsync(CaptureCrmSourceEventCommand request, CancellationToken cancellationToken)
    {
        var source = await authenticator.SourceAsync(request.SourceId, cancellationToken).ConfigureAwait(false);
        var signature = authenticator.Authenticate(source, request.Call, allowApiKey: false);
        var fields = CrmIntakeBody.Parse(request.Call);
        var type = Read("type");
        if (type is null || !CrmLeadEventTypes.All.Contains(type, StringComparer.Ordinal))
        {
            throw new FieldRuleViolationException("crm_webhook_event_type", "type", "The event type is not valid.");
        }

        var external = Read("external_id");
        if (external is { Length: > 191 })
        {
            external = external[..191];
        }

        DateTime? occurred = DateTime.TryParse(Read("occurred_at"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed
            : null;
        var email = CrmLeadNormalizer.Email(Read("email"));
        var phone = CrmLeadNormalizer.Phone(Read("phone"), country: null);
        if (email is null && phone is null)
        {
            throw new FieldRuleViolationException("crm_webhook_contact", "email", "An email address or a phone number is required.");
        }

        authenticator.Claim(source.Id, signature, external);
        var matches = await leads.ListAsync(l => (email != null && l.Email == email) || (phone != null && l.PhoneE164 == phone), cancellationToken).ConfigureAwait(false);
        var lead = matches.OrderBy(l => l.MergedIntoLeadId is null ? 0 : 1).ThenByDescending(l => l.CreatedAt).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(CrmLead), Guid.Empty);
        if (lead.MergedIntoLeadId is { } survivor)
        {
            lead = await leads.GetByIdAsync(survivor, cancellationToken).ConfigureAwait(false) ?? lead;
        }

        JsonElement? metadata = fields.TryGetValue("metadata", out var details) ? details : null;
        var (entry, created) = await recorder.RecordAsync(lead, type, occurred, metadata, external, cancellationToken).ConfigureAwait(false);
        return new CrmCaptureEventDto(lead.Id, entry.Id, lead.Score, lead.Rating, created);

        string? Read(string name) => fields.TryGetValue(name, out var value) ? CrmIntakeBody.Text(value) : null;
    }
}
