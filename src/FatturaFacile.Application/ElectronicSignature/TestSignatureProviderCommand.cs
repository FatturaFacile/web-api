// <copyright file="TestSignatureProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Tests the connection of a provider configuration and records the outcome on it.</summary>
/// <param name="Id">The configuration.</param>
public sealed record TestSignatureProviderCommand(Guid Id) : ICommand<SignatureProviderConfigDto>, ITransactionalRequest;
