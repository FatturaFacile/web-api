// <copyright file="ChallengePublicSigningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Starts the identity check of a recipient (sends the one-time code for the SMS method).</summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Ip">The network address of the visitor.</param>
/// <param name="UserAgent">The browser of the visitor.</param>
public sealed record ChallengePublicSigningCommand(string? Token, string? Ip, string? UserAgent) : ICommand<SignatureChallengeDto>;
