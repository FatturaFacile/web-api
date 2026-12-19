// <copyright file="RemindSignatureEnvelopeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Sends the signing link again to the recipients whose turn it is.</summary>
/// <param name="Id">The envelope.</param>
/// <param name="Ip">The network address of the user.</param>
/// <param name="UserAgent">The browser of the user.</param>
public sealed record RemindSignatureEnvelopeCommand(Guid Id, string? Ip, string? UserAgent) : ICommand<SignatureReminderDto>, ITransactionalRequest;
