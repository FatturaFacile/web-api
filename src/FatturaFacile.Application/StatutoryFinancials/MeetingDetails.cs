// <copyright file="MeetingDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The meeting of the minutes.</summary>
public sealed record MeetingDetails
{
    /// <summary>Gets the date as written in the minutes.</summary>
    public string? MeetingDate { get; init; }

    /// <summary>Gets the place.</summary>
    public string? MeetingPlace { get; init; }

    /// <summary>Gets the chair.</summary>
    public string? Chair { get; init; }

    /// <summary>Gets the secretary.</summary>
    public string? Secretary { get; init; }

    /// <summary>Gets the people present.</summary>
    public IReadOnlyList<string> Attendees { get; init; } = [];
}
