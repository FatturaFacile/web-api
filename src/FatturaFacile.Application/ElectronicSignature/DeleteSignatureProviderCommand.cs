// <copyright file="DeleteSignatureProviderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Deletes a provider configuration, unless an open envelope still uses it.</summary>
/// <param name="Id">The configuration.</param>
public sealed record DeleteSignatureProviderCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
