// <copyright file="PreviewSequenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Shows the numbers a pattern would produce, without saving anything.</summary>
public sealed record PreviewSequenceQuery : IQuery<SequencePreviewDto>
{
    /// <summary>Gets the branch.</summary>
    public Guid? BranchId { get; init; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Guid? SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the fiscal year; the current one when not sent.</summary>
    public int? FiscalYear { get; init; }

    /// <summary>Gets the pattern.</summary>
    public string? PrefixPattern { get; init; }

    /// <summary>Gets the digits of the number.</summary>
    public int? PaddingLength { get; init; }

    /// <summary>Gets the last number issued.</summary>
    public int? CurrentLastNumber { get; init; }
}
