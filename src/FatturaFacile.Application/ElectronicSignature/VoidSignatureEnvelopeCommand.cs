// <copyright file="VoidSignatureEnvelopeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Voids an envelope that has not been completed: the links stop working and the recipients are told.</summary>
/// <param name="Id">The envelope.</param>
/// <param name="Reason">Why the envelope is voided; the recipients receive it.</param>
/// <param name="Ip">The network address of the user.</param>
/// <param name="UserAgent">The browser of the user.</param>
public sealed record VoidSignatureEnvelopeCommand(Guid Id, string? Reason, string? Ip, string? UserAgent) : ICommand<SignatureEnvelopeDto>, ITransactionalRequest;
