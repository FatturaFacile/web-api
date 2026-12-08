// <copyright file="CreateItalianVatSectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Creates a sectional ("POST /api/v1/italian-vat/sections", Laravel "StoreSectionRequest").
/// </summary>
public sealed record CreateItalianVatSectionCommand : ICommand<ItalianVatSectionDto>, ITransactionalRequest
{
    /// <summary>Gets the register.</summary>
    public string? RegisterType { get; init; }

    /// <summary>Gets the code (letters, digits and hyphens).</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the default document kind.</summary>
    public string? DocumentKind { get; init; }

    /// <summary>Gets a value indicating whether lines can be recorded; true when not sent.</summary>
    public bool? IsActive { get; init; }
}
