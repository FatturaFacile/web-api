// <copyright file="SendChallengeCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Sends the one-time code of a pending challenge through its e-mail or SMS channel.
/// </summary>
/// <param name="ChallengeToken">The token returned by the sign-in.</param>
/// <param name="Method">The channel ("email" or "sms").</param>
public sealed record SendChallengeCodeCommand(string? ChallengeToken, string Method) : ICommand<bool>;
