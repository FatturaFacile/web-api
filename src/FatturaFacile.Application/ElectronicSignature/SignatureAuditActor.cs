// <copyright file="SignatureAuditActor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Who did something to an envelope, as written to its audit trail.</summary>
/// <param name="Type">The kind: user, recipient, provider or system.</param>
/// <param name="Id">The identifier of the actor.</param>
/// <param name="Ip">The network address.</param>
/// <param name="UserAgent">The browser.</param>
public sealed record SignatureAuditActor(string Type, string? Id, string? Ip, string? UserAgent)
{
    /// <summary>Gets the platform itself (scheduled work, sealing).</summary>
    public static SignatureAuditActor System { get; } = new("system", Id: null, Ip: null, UserAgent: null);

    /// <summary>Creates a member of the company.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <returns>The actor.</returns>
    public static SignatureAuditActor User(Guid? userId, string? ip, string? userAgent) =>
        new("user", userId?.ToString("D", CultureInfo.InvariantCulture), ip, userAgent);

    /// <summary>Creates a recipient who holds a signing link.</summary>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <returns>The actor.</returns>
    public static SignatureAuditActor Recipient(Guid recipientId, string? ip, string? userAgent) =>
        new("recipient", recipientId.ToString("D", CultureInfo.InvariantCulture), ip, userAgent);
}
