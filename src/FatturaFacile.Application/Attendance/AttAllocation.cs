// <copyright file="AttAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>The compensation of the approved overtime of one employee at the monthly close.</summary>
public sealed record AttAllocation
{
    /// <summary>Gets the position of the allocation in the request, for the error messages.</summary>
    public int Index { get; init; }

    /// <summary>Gets the person.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the compensation, one of the compensation modes.</summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>Gets the approved overtime in minutes; all the overtime when missing.</summary>
    public Optional<int?> ApprovedMinutes { get; init; }
}
