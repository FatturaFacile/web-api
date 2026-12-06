// <copyright file="LoginChallengeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// The answer of a password sign-in that needs a second factor.
/// </summary>
/// <param name="ChallengeToken">The opaque token (64 hexadecimal characters) to present with the answer.</param>
/// <param name="Methods">The methods the user may answer with.</param>
/// <param name="ExpiresIn">The validity of the challenge, in seconds.</param>
/// <param name="TokenMode">"cookie" or "bearer".</param>
public sealed record LoginChallengeResult(string ChallengeToken, IReadOnlyList<string> Methods, int ExpiresIn, string TokenMode);
