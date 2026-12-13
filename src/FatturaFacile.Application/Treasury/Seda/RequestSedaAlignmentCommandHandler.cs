// <copyright file="RequestSedaAlignmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Application.Treasury.SddMandates;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Handles <see cref="RequestSedaAlignmentCommand"/>.</summary>
/// <param name="store">The mandate store.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="messages">The messages.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RequestSedaAlignmentCommandHandler(
    SddMandateStore store,
    IRepository<SddMandate> mandates,
    IRepository<SedaMessage> messages,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RequestSedaAlignmentCommand, SedaMessageDto>
{
    /// <inheritdoc/>
    public Task<SedaMessageDto> Handle(RequestSedaAlignmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Same(string left, string right) => string.Equals(left, right, StringComparison.Ordinal);

    private static bool IsAllowed(SddMandate mandate, string type) => type switch
    {
        SedaMessageTypes.Activation => Same(mandate.Status, SddMandateStatuses.Active)
            && !Same(mandate.SedaStatus, SddSedaStatuses.Confirmed)
            && !Same(mandate.SedaStatus, SddSedaStatuses.Pending),
        SedaMessageTypes.Modification => mandate.IsInForce && mandate.AmendmentCount > 0 && !Same(mandate.SedaStatus, SddSedaStatuses.Pending),
        _ => !mandate.IsInForce,
    };

    private async Task<SedaMessageDto> HandleCoreAsync(RequestSedaAlignmentCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.MandateId, cancellationToken).ConfigureAwait(false);
        var type = request.Type.Value!;
        if (!IsAllowed(mandate, type))
        {
            throw SedaErrors.NotAllowed(type);
        }

        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var now = clock.UtcNow;
        var reference = "SEDA" + now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + SddIdentifiers.Random(8);
        var message = new SedaMessage
        {
            MandateId = mandate.Id,
            MessageType = type,
            Reference = reference,
            Payload = SedaXmlBuilder.Build(mandate, type, reference, tenant?.LegalName ?? string.Empty, request.Reason.Value, now),
        };
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        if (!Same(type, SedaMessageTypes.Cancellation))
        {
            mandate.SedaStatus = SddSedaStatuses.Pending;
            mandates.Update(mandate);
        }

        await store.LogAsync(mandate, SddMandateEventTypes.SedaSent, new { type, reference }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SedaMessageDto>(message);
    }
}
