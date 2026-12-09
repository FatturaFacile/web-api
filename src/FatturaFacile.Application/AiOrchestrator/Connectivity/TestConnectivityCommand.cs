// <copyright file="TestConnectivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// Tests the connection to the provider of a capability, with the stored settings or with the values being edited (Laravel
/// "TestAiProviderConnectivityQuery"). Nothing is stored.
/// </summary>
public sealed record TestConnectivityCommand : IRequest<ConnectivityResultDto>
{
    /// <summary>Gets the capability (required).</summary>
    public Optional<string?> TaskCapability { get; init; }

    /// <summary>Gets the route to test, "primary" (default) or "fallback".</summary>
    public Optional<string?> Target { get; init; }

    /// <summary>Gets the provider being edited; the stored one when none is sent.</summary>
    public Optional<string?> Provider { get; init; }

    /// <summary>Gets the model being edited.</summary>
    public Optional<string?> Model { get; init; }

    /// <summary>Gets the endpoint being edited.</summary>
    public Optional<string?> EndpointBaseUrl { get; init; }

    /// <summary>Gets the API key being edited.</summary>
    public Optional<string?> ApiKey { get; init; }
}
