// <copyright file="PagoPaGatewayTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>Where and how the services of a configuration are reached; the secrets are revealed.</summary>
/// <param name="ConfigId">The configuration.</param>
/// <param name="GpdBaseUrl">The address of the GPD services.</param>
/// <param name="ApiKey">The key of the services.</param>
/// <param name="AppIoApiKey">The key of the service on the App IO.</param>
public sealed record PagoPaGatewayTarget(Guid ConfigId, string? GpdBaseUrl, string ApiKey, string AppIoApiKey);
