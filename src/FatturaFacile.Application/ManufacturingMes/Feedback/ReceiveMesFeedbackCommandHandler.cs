// <copyright file="ReceiveMesFeedbackCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using MediatR;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>Processes each event on its own.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="processor">The processor.</param>
public sealed class ReceiveMesFeedbackCommandHandler(MesCallerAuthenticator authenticator, MesFeedbackProcessor processor)
    : IRequestHandler<ReceiveMesFeedbackCommand, MesFeedbackResultDto>
{
    /// <summary>The largest batch.</summary>
    public const int MaximumEvents = 100;

    /// <inheritdoc/>
    public Task<MesFeedbackResultDto> Handle(ReceiveMesFeedbackCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MesFeedbackResultDto> HandleCoreAsync(ReceiveMesFeedbackCommand request, CancellationToken cancellationToken)
    {
        var tenantId = authenticator.Authenticate(request.Credentials);
        List<MesEventResultDto> results = [];
        foreach (var item in EdgeBody.Items(request.Credentials.Body, "events", MaximumEvents, out _))
        {
            results.Add(await processor.ProcessAsync(item as JsonObject ?? [], tenantId, cancellationToken).ConfigureAwait(false));
        }

        return new MesFeedbackResultDto(results);
    }
}
