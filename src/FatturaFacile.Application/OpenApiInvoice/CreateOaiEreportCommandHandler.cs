// <copyright file="CreateOaiEreportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="CreateOaiEreportCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="reports">The reports.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOaiEreportCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiEreports reports, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOaiEreportCommand, OaiEreportDto>
{
    /// <inheritdoc/>
    public Task<OaiEreportDto> Handle(CreateOaiEreportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiEreportDto> HandleCoreAsync(CreateOaiEreportCommand request, CancellationToken cancellationToken)
    {
        var payload = OaiPayloadFields.ForEreport(request.Body);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.CreateEreport(payload), cancellationToken).ConfigureAwait(false);
        var answer = reply.Record;
        foreach (var name in (string[])["fiscal_id", "type_code", "document_id"])
        {
            if (!answer.ContainsKey(name))
            {
                answer[name] = payload[name]?.DeepClone();
            }
        }

        var row = await reports.FindOrAddAsync(OaiEreportKinds.Report, OaiText.Read(answer, "id"), cancellationToken).ConfigureAwait(false);
        OaiEreports.Apply(row, answer, clock.UtcNow);
        row.RequestPayloadJson = OaiRedactor.Redact(payload)?.ToJsonString();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiEreportDto>(row);
    }
}
