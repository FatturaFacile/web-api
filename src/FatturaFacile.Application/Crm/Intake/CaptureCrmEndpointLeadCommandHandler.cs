// <copyright file="CaptureCrmEndpointLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.LeadAdmin;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Handles <see cref="CaptureCrmEndpointLeadCommand"/>.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="capture">The capture.</param>
/// <param name="endpoints">The addresses of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CaptureCrmEndpointLeadCommandHandler(
    CrmIntakeAuthenticator authenticator,
    CrmLeadCapture capture,
    IRepository<CrmLeadWebhookEndpoint> endpoints,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CaptureCrmEndpointLeadCommand, CrmEndpointCaptureDto>
{
    /// <inheritdoc/>
    public Task<CrmEndpointCaptureDto> Handle(CaptureCrmEndpointLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmEndpointCaptureDto> HandleCoreAsync(CaptureCrmEndpointLeadCommand request, CancellationToken cancellationToken)
    {
        var found = await authenticator.EndpointAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var signature = authenticator.Authenticate(found, request.Call);
        var intake = CrmIntakeMapper.Map(CrmIntakeBody.Parse(request.Call), CrmFieldMap.Read(found.FieldMap));
        if (intake.Lead.Email is null && intake.Lead.Phone is null)
        {
            throw new FieldRuleViolationException("crm_webhook_contact", "email", "An email address or a phone number is required.");
        }

        authenticator.Claim(found.Id, signature, intake.ExternalId);
        var outcome = await capture.CaptureAsync(intake, found.LeadSourceId, found.DuplicateStrategy, cancellationToken).ConfigureAwait(false);
        var endpoint = await endpoints.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (endpoint is not null)
        {
            endpoint.ReceivedCount++;
            endpoint.LastReceivedAt = clock.UtcNow;
            endpoints.Update(endpoint);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var lead = outcome.Lead;
        var duplicates = outcome.Duplicates.Where(m => string.Equals(m.RecordType, "lead", StringComparison.Ordinal)).Select(m => m.RecordId).ToList();
        return new CrmEndpointCaptureDto(
            new CrmCapturedLeadDto(lead.Id, lead.Status, lead.Score, lead.Rating),
            string.Equals(outcome.Status, "merged", StringComparison.Ordinal),
            duplicates,
            string.Equals(outcome.Status, "created", StringComparison.Ordinal));
    }
}
