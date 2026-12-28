// <copyright file="SiemThreatBlocklist.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Siem;

/// <summary>The addresses a user may not open a session from for a while. Kept in the memory of the process.</summary>
/// <param name="clock">The clock.</param>
public sealed class SiemThreatBlocklist(IDateTimeProvider clock)
{
    private readonly ConcurrentDictionary<string, DateTime> _blocked = new(StringComparer.Ordinal);

    /// <summary>Blocks an address for a user.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="ipAddress">The address.</param>
    /// <param name="duration">For how long.</param>
    public void Block(Guid userId, string? ipAddress, TimeSpan duration) => _blocked[Key(userId, ipAddress)] = clock.UtcNow.Add(duration);

    /// <summary>Tells whether an address is blocked for a user.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="ipAddress">The address.</param>
    /// <returns><see langword="true"/> while the block lasts.</returns>
    public bool IsBlocked(Guid userId, string? ipAddress) => _blocked.TryGetValue(Key(userId, ipAddress), out var until) && until > clock.UtcNow;

    private static string Key(Guid userId, string? ipAddress) => $"{userId:N}:{ipAddress}";
}
