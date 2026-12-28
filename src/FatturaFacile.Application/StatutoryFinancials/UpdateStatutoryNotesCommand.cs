// <copyright file="UpdateStatutoryNotesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Changes tables and texts of the notes; what is not sent stays.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Tables">The tables by name.</param>
/// <param name="Sections">The sections.</param>
public sealed record UpdateStatutoryNotesCommand(Guid Id, JsonElement? Tables, IReadOnlyList<JsonElement>? Sections)
    : ICommand<NotesDto>, ITransactionalRequest;
