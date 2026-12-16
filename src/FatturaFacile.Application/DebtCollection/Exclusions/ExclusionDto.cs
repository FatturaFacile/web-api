// <copyright file="ExclusionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>An exclusion of a customer, or of one open item, from dunning.</summary>
public sealed record ExclusionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the customer; <see langword="null"/> when the customer no longer exists.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the open item; <see langword="null"/> when every item of the customer is excluded.</summary>
    public Guid? ReceivableItemId { get; init; }

    /// <summary>Gets the type: manual, dispute or legal_hold.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the exclusion was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the exclusion was lifted.</summary>
    public DateTime? ReleasedAt { get; init; }

    /// <summary>Gets the note written when the exclusion was lifted.</summary>
    public string? ReleaseNote { get; init; }
}
