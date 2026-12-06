// <copyright file="MemberAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.TenantUsers;

/// <summary>
/// The account data of a member of a tenant.
/// </summary>
/// <param name="Id">The user identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="IsActive">Whether the account is active.</param>
/// <param name="LockedUntil">The end of the sign-in lockout, or <see langword="null"/> when there is none.</param>
/// <param name="FailedAttempts">The consecutive failed sign-ins.</param>
/// <param name="CreatedAt">The creation instant.</param>
public sealed record MemberAccount(Guid Id, string Name, string Email, bool IsActive, DateTime? LockedUntil, int FailedAttempts, DateTime? CreatedAt);
