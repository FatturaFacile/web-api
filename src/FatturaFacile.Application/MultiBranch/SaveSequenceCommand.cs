// <copyright file="SaveSequenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Creates a sectional sequence, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveSequenceCommand : ICommand<SectionalSequenceDto>, ITransactionalRequest
{
    /// <summary>Gets the sequence to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the branch.</summary>
    public Optional<Guid?> BranchId { get; init; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Optional<Guid?> SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the document type.</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the pattern.</summary>
    public Optional<string?> PrefixPattern { get; init; }

    /// <summary>Gets the digits of the number.</summary>
    public Optional<int?> PaddingLength { get; init; }

    /// <summary>Gets whether the chronological lock is on.</summary>
    public Optional<bool?> StrictChronologicalLock { get; init; }

    /// <summary>Gets the SDI series.</summary>
    public Optional<string?> SdiSeriesCode { get; init; }
}
