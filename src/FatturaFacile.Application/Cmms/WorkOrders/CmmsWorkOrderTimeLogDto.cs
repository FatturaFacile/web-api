// <copyright file="CmmsWorkOrderTimeLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Labour booked on a work order.</summary>
public sealed record CmmsWorkOrderTimeLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets who worked.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTime? EndedAt { get; init; }

    /// <summary>Gets the minutes.</summary>
    public int Minutes { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Notes { get; init; }
}
