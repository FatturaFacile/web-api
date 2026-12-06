// <copyright file="RefreshSsoDiscoveryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Re-reads the discovery document of the issuer of the tenant provider and stores the endpoints.
/// </summary>
public sealed record RefreshSsoDiscoveryCommand : ICommand<SsoProviderDto>, ITransactionalRequest;
