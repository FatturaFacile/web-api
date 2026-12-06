// <copyright file="ValidateResetTokenQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Checks that a password reset token can still be redeemed.
/// </summary>
/// <param name="Token">The opaque token of the reset link.</param>
public sealed record ValidateResetTokenQuery(string? Token) : IQuery<bool>;
