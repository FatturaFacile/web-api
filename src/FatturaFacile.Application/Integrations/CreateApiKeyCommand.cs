// <copyright file="CreateApiKeyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations;

/// <summary>Creates an API key.</summary>
/// <param name="Name">The name.</param>
/// <param name="Scopes">The scopes.</param>
/// <param name="ExpiresAt">The expiry, if any.</param>
public sealed record CreateApiKeyCommand(string? Name, IReadOnlyList<string>? Scopes, DateTimeOffset? ExpiresAt)
    : ICommand<IssuedApiKeyDto>, ITransactionalRequest;
