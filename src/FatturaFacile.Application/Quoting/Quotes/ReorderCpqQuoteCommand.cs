// <copyright file="ReorderCpqQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Reorders the sections and the lines of a draft, also across sections ("POST /api/v1/cpq/quotes/{id}/reorder").
/// </summary>
/// <param name="Id">The draft.</param>
public sealed record ReorderCpqQuoteCommand(Guid Id) : ICommand<CpqQuoteDto>, ITransactionalRequest
{
    /// <summary>Gets the section identifiers in their new order (required, may be empty).</summary>
    public Optional<IReadOnlyList<string>?> SectionOrder { get; init; }

    /// <summary>Gets the lines in their new order (required, may be empty).</summary>
    public Optional<IReadOnlyList<CpqLineOrderInput>?> LineOrder { get; init; }
}
