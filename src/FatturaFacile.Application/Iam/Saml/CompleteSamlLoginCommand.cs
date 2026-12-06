// <copyright file="CompleteSamlLoginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Completes a SAML sign-in at the assertion consumer service.
/// </summary>
/// <param name="TenantId">The tenant of the route.</param>
/// <param name="SamlResponse">The base64 response.</param>
/// <param name="RelayState">The relay state issued at the start.</param>
public sealed record CompleteSamlLoginCommand(Guid TenantId, string? SamlResponse, string? RelayState) : ICommand<SsoLoginResult>, ITransactionalRequest;
