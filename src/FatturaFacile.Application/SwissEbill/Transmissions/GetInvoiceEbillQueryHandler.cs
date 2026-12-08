// <copyright file="GetInvoiceEbillQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="GetInvoiceEbillQuery"/>.
/// </summary>
/// <param name="loader">The invoice loader.</param>
/// <param name="settings">The issuers.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="events">The event trail.</param>
public sealed class GetInvoiceEbillQueryHandler(
    EbillInvoiceLoader loader,
    EbillSettingStore settings,
    IRepository<EbillTransmission> transmissions,
    IRepository<EbillTransmissionEvent> events)
    : IRequestHandler<GetInvoiceEbillQuery, InvoiceEbillDto>
{
    /// <inheritdoc />
    public Task<InvoiceEbillDto> Handle(GetInvoiceEbillQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceEbillDto> HandleCoreAsync(GetInvoiceEbillQuery request, CancellationToken cancellationToken)
    {
        var data = await loader.LoadAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        var invoiceId = request.InvoiceId;
        var all = await transmissions.ListAsync(t => t.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        var ids = all.Select(t => t.Id).ToList();
        var trail = await events.ListAsync(e => ids.Contains(e.TransmissionId), cancellationToken).ConfigureAwait(false);
        var byTransmission = trail.ToLookup(e => e.TransmissionId);
        var setting = await settings.FindDefaultAsync(cancellationToken).ConfigureAwait(false);
        var violations = EbillPreflight.Violations(data, setting);
        var rows = all
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Select(t => EbillTransmissionPresenter.Present(t) with { Events = EbillTransmissionPresenter.Timeline(byTransmission[t.Id]) })
            .ToList();
        return new InvoiceEbillDto(rows, violations, violations.Count == 0 && !all.Any(t => EbillTransmissionStatuses.IsActive(t.Status)));
    }
}
