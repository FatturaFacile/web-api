// <copyright file="ExportIntrastatDeclarationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Builds one file with the declarations of the company that are listed.</summary>
public sealed record ExportIntrastatDeclarationsCommand : ICommand<IntrastatFile>, ITransactionalRequest
{
    /// <summary>Gets the declarations, as the identifiers the client sent.</summary>
    public Optional<IReadOnlyList<string>?> DeclarationIds { get; init; }

    /// <summary>Gets what is needed to build the file.</summary>
    public IntrastatFileRequest File { get; init; } = new();
}
