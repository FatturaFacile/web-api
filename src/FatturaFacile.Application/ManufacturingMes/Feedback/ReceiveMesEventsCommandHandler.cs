// <copyright file="ReceiveMesEventsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using MediatR;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>Translates each relayed message into a feedback event and processes it.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="processor">The processor.</param>
public sealed class ReceiveMesEventsCommandHandler(MesCallerAuthenticator authenticator, MesFeedbackProcessor processor)
    : IRequestHandler<ReceiveMesEventsCommand, MesWireResultsDto>
{
    /// <inheritdoc/>
    public Task<MesWireResultsDto> Handle(ReceiveMesEventsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MesWireResultsDto> HandleCoreAsync(ReceiveMesEventsCommand request, CancellationToken cancellationToken)
    {
        var tenantId = authenticator.Authenticate(request.Credentials);
        List<MesWireResultDto> results = [];
        foreach (var item in EdgeBody.Items(request.Credentials.Body, "events", ReceiveMesFeedbackCommandHandler.MaximumEvents, out _))
        {
            var wire = item as JsonObject ?? [];
            var translated = MesWireEventTranslator.Translate(wire, tenantId);
            var id = EdgeBody.Text(wire["id"]);
            if (translated is null)
            {
                results.Add(new MesWireResultDto(id, MesEventStatuses.Rejected, "mes.event.unsupported_shape: A scrap correction needs the run, its totals and the operation."));
                continue;
            }

            var result = await processor.ProcessAsync(translated, tenantId, cancellationToken).ConfigureAwait(false);
            var message = result.Problem is { } problem ? problem.Code + ": " + problem.Detail : null;
            results.Add(new MesWireResultDto(id, result.Status, message));
        }

        return new MesWireResultsDto(results);
    }
}
