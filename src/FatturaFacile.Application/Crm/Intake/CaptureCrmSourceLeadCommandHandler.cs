// <copyright file="CaptureCrmSourceLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.LeadAdmin;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Handles <see cref="CaptureCrmSourceLeadCommand"/>.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="capture">The capture.</param>
/// <param name="sources">The sources of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CaptureCrmSourceLeadCommandHandler(
    CrmIntakeAuthenticator authenticator,
    CrmLeadCapture capture,
    IRepository<CrmLeadSource> sources,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CaptureCrmSourceLeadCommand, CrmCaptureResultDto>
{
    /// <inheritdoc/>
    public Task<CrmCaptureResultDto> Handle(CaptureCrmSourceLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCaptureResultDto> HandleCoreAsync(CaptureCrmSourceLeadCommand request, CancellationToken cancellationToken)
    {
        var found = await authenticator.SourceAsync(request.SourceId, cancellationToken).ConfigureAwait(false);
        var signature = authenticator.Authenticate(found, request.Call, allowApiKey: true);
        var intake = CrmIntakeMapper.Map(CrmIntakeBody.Parse(request.Call), CrmFieldMap.Read(found.FieldMapping));
        intake.Lead.ProductLine ??= found.DefaultProductLine;
        intake.Lead.Tags = Common.CrmText.Tags([found.Type]);
        authenticator.Claim(found.Id, signature, intake.ExternalId);
        var source = await sources.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
        if (source is not null)
        {
            source.LastReceivedAt = clock.UtcNow;
            sources.Update(source);
        }

        var outcome = await capture.CaptureAsync(intake, found.Id, strategy: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var lead = outcome.Lead;
        return new CrmCaptureResultDto(lead.Id, outcome.Status, lead.Score, lead.Rating, lead.AssignedUserId);
    }
}
