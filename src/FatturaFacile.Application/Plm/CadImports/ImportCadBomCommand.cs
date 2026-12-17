// <copyright file="ImportCadBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Imports a CAD bill of materials and compares it with the manufacturing bill of the product.</summary>
public sealed record ImportCadBomCommand : ICommand<CadImportDto>, ITransactionalRequest
{
    /// <summary>Gets the CAD system.</summary>
    public Optional<string?> CadSourceSystem { get; init; }

    /// <summary>Gets the product code.</summary>
    public Optional<string?> ProductCode { get; init; }

    /// <summary>Gets the revision label.</summary>
    public Optional<string?> RevisionCode { get; init; }

    /// <summary>Gets the name of the bill.</summary>
    public Optional<string?> BomName { get; init; }

    /// <summary>Gets the raw export.</summary>
    public Optional<string?> RawPayload { get; init; }

    /// <summary>Gets the format of the export.</summary>
    public Optional<string?> PayloadFormat { get; init; }

    /// <summary>Gets the structured parts, preferred over the raw export.</summary>
    public Optional<IReadOnlyList<CadPartInput>?> Parts { get; init; }

    /// <summary>Gets the metadata of the source file.</summary>
    public Optional<JsonElement?> SourceFileMetadata { get; init; }

    /// <summary>Gets the CAD attachments.</summary>
    public Optional<JsonElement?> CadAttachments { get; init; }

    /// <summary>Gets whether unknown items are created, true by default.</summary>
    public Optional<bool?> AutoCreateMissingParts { get; init; }

    /// <summary>Gets whether the first level is written to the manufacturing bill.</summary>
    public Optional<bool?> CommitToMbom { get; init; }
}
