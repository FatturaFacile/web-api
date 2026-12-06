// <copyright file="MfaAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// The second factor view of an account.
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="IsActive">Whether the account is active.</param>
/// <param name="IsPlatformAdmin">Whether the user is a platform administrator.</param>
/// <param name="TwoFactorEnabled">Whether a second factor is enabled.</param>
/// <param name="TwoFactorConfirmedAt">The instant the authenticator was confirmed.</param>
public sealed record MfaAccount(Guid Id, string Name, string Email, bool IsActive, bool IsPlatformAdmin, bool TwoFactorEnabled, DateTime? TwoFactorConfirmedAt);
