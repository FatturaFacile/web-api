// <copyright file="AdminAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The account fields the platform administration needs.
/// </summary>
/// <param name="Id">The user identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="IsActive">Whether the account is active.</param>
/// <param name="EmailVerifiedAt">When the e-mail address was verified, if it was.</param>
/// <param name="Locale">The preferred locale.</param>
public sealed record AdminAccount(Guid Id, string Name, string Email, bool IsActive, DateTime? EmailVerifiedAt, string Locale);
