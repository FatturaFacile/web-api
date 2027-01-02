// <copyright file="SupplierPortalSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A supplier session; the token is only present when it was just issued.</summary>
/// <param name="Token">The bearer token.</param>
/// <param name="ExpiresAt">The expiry.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CompanyName">The supplier name.</param>
/// <param name="UserId">The portal user.</param>
/// <param name="UserName">The portal user name.</param>
/// <param name="Role">The organization role.</param>
public sealed record SupplierPortalSessionDto(string? Token, DateTime ExpiresAt, Guid SupplierId, string CompanyName, Guid? UserId, string? UserName, string Role)
{
    /// <summary>Gets the outcome of a sign-in.</summary>
    public string Status { get; init; } = "AUTHENTICATED";

    /// <summary>Gets the kind of token.</summary>
    public string TokenType { get; init; } = "Bearer";

    /// <summary>Gets how the session was opened.</summary>
    public string AuthMethod { get; init; } = "session";

    /// <summary>Gets the company the supplier belongs to.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the portal user, when the session belongs to one.</summary>
    public PortalUserDto? User { get; init; }

    /// <summary>Gets the supplier.</summary>
    public SupplierSessionSupplierDto Supplier => new(SupplierId, CompanyName, TenantId);

    /// <summary>Gets the session window.</summary>
    /// <remarks>A user with a second factor only gets a session through it, and enabling it ends the other sessions.</remarks>
    public SupplierSessionWindowDto Session => new(ExpiresAt, User?.TwoFactorEnabled ?? false);

    /// <summary>Gets the second step asked instead of a session; set only when a sign-in is not finished.</summary>
    [JsonIgnore]
    public SupplierSecondFactorDto? SecondFactor { get; init; }

    /// <summary>Gets the purpose of the redeemed link.</summary>
    public string? Purpose { get; init; }

    /// <summary>Gets the kind of record the redeemed link opens.</summary>
    public string? SubjectType { get; init; }

    /// <summary>Gets the record the redeemed link opens.</summary>
    public Guid? SubjectId { get; init; }
}
