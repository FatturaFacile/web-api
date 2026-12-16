// <copyright file="UpdateTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Templates;

/// <summary>Edits a notice text. A seeded default is never changed: the company gets a copy of its own.</summary>
public sealed record UpdateTemplateCommand : ICommand<TemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the text.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the subject; the current one by default.</summary>
    public Optional<string?> Subject { get; init; }

    /// <summary>Gets the body.</summary>
    public Optional<string?> Body { get; init; }
}
