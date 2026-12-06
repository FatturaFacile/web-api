// <copyright file="ResolvedChallenge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// A challenge found for a presented token.
/// </summary>
/// <param name="TokenHash">The digest of the token.</param>
/// <param name="Challenge">The challenge.</param>
public sealed record ResolvedChallenge(string TokenHash, TwoFactorChallenge Challenge);
