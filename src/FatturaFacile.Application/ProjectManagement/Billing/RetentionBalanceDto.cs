// <copyright file="RetentionBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The guarantee retention of a billing contract.</summary>
public sealed record RetentionBalanceDto
{
    /// <summary>Gets the amount withheld.</summary>
    public decimal Withheld { get; init; }

    /// <summary>Gets the amount released.</summary>
    public decimal Released { get; init; }

    /// <summary>Gets the amount still held.</summary>
    public decimal Balance { get; init; }

    /// <summary>Gets the release rule.</summary>
    public string ReleaseRule { get; init; } = string.Empty;

    /// <summary>Gets the end of the warranty.</summary>
    public DateOnly? ReleaseDate { get; init; }
}
