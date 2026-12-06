// <copyright file="AuthMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// A message of an authentication flow, handed to <see cref="IAuthMailer"/>.
/// </summary>
/// <param name="Kind">The kind of message.</param>
/// <param name="ToEmail">The recipient address.</param>
/// <param name="ToName">The recipient display name.</param>
/// <param name="Locale">The locale of the message.</param>
/// <param name="Token">The opaque token to embed in the link; never log it.</param>
/// <param name="ExpiresAt">The expiry of the token (UTC).</param>
public sealed record AuthMail(AuthMailKind Kind, string ToEmail, string ToName, string Locale, string Token, DateTime ExpiresAt);
