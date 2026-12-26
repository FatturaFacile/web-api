// <copyright file="RotateApiKeyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations;

/// <summary>Replaces a key: the old one is revoked at once.</summary>
/// <param name="Id">The key.</param>
public sealed record RotateApiKeyCommand(Guid Id) : ICommand<IssuedApiKeyDto>, ITransactionalRequest;
