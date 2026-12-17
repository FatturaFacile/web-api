// <copyright file="ProcedureFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>The editable fields of a procedure.</summary>
public abstract record ProcedureFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the text.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the document; refused until a document system exists.</summary>
    public Optional<Guid?> DocumentId { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerId { get; init; }

    /// <summary>Gets the review date.</summary>
    public Optional<DateOnly?> ReviewDueDate { get; init; }
}
