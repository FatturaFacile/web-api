// <copyright file="AllocateNumberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Takes the next number of a sequence, named directly or by branch, document type, year and activity.</summary>
public sealed record AllocateNumberCommand : ICommand<AllocatedNumberDto>, ITransactionalRequest
{
    /// <summary>Gets the sequence.</summary>
    public Guid? SequenceId { get; init; }

    /// <summary>Gets the branch.</summary>
    public Guid? BranchId { get; init; }

    /// <summary>Gets the document type.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the fiscal year; that of the document date when not sent.</summary>
    public int? FiscalYear { get; init; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Guid? SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; init; }
}
