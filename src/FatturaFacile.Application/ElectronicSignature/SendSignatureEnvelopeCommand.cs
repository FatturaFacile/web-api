// <copyright file="SendSignatureEnvelopeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Sends a draft envelope to its recipients.</summary>
/// <param name="Id">The envelope.</param>
/// <param name="Ip">The network address of the user.</param>
/// <param name="UserAgent">The browser of the user.</param>
public sealed record SendSignatureEnvelopeCommand(Guid Id, string? Ip, string? UserAgent) : ICommand<SignatureEnvelopeDto>, ITransactionalRequest;
