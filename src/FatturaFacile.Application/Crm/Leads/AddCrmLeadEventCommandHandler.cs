// <copyright file="AddCrmLeadEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="AddCrmLeadEventCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="recorder">The recorder.</param>
public sealed class AddCrmLeadEventCommandHandler(IRepository<CrmLead> leads, CrmLeadEventRecorder recorder)
    : IRequestHandler<AddCrmLeadEventCommand, CrmLeadEventResultDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadEventResultDto> Handle(AddCrmLeadEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadEventResultDto> HandleCoreAsync(AddCrmLeadEventCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        var (entry, created) = await recorder.RecordAsync(lead, request.Type!, request.OccurredAt, request.Metadata, request.ExternalId, cancellationToken).ConfigureAwait(false);
        return new CrmLeadEventResultDto(CrmLeadEventDto.From(entry), created);
    }
}
