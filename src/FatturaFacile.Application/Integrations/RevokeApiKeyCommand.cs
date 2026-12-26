// <copyright file="RevokeApiKeyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations;

/// <summary>Revokes a key; the record stays.</summary>
/// <param name="Id">The key.</param>
public sealed record RevokeApiKeyCommand(Guid Id) : ICommand<ApiKeyDto>, ITransactionalRequest;
