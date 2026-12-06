// <copyright file="MfaReportRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// One member in the second factor compliance report.
/// </summary>
/// <param name="UserId">The user identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Role">The role in the tenant.</param>
/// <param name="Suspended">Whether the membership is suspended.</param>
/// <param name="TwoFactorEnabled">Whether a second factor is enabled.</param>
/// <param name="EnrolledAt">The instant the second factor was confirmed.</param>
/// <param name="Status">"enrolled" or "not_enrolled".</param>
public sealed record MfaReportRowDto(Guid UserId, string Name, string Email, string Role, bool Suspended, bool TwoFactorEnabled, DateTime? EnrolledAt, string Status);
