// <copyright file="GetStatutoryNotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Gets the notes of a dossier.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetStatutoryNotesQuery(Guid Id) : IQuery<NotesDto?>;
