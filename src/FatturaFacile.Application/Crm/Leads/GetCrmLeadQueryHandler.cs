// <copyright file="GetCrmLeadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="GetCrmLeadQuery"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetCrmLeadQueryHandler(
    IRepository<CrmLead> leads,
    CrmLeadPresenter presenter)
    : IRequestHandler<GetCrmLeadQuery, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(GetCrmLeadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(GetCrmLeadQuery request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        return (await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0];
    }
}
