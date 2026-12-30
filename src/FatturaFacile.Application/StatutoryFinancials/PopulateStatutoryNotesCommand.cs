// <copyright file="PopulateStatutoryNotesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Fills the notes from the subledgers; texts a user changed are kept.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="OverwriteNarrative">Whether to replace the changed texts too.</param>
public sealed record PopulateStatutoryNotesCommand(Guid Id, bool OverwriteNarrative) : ICommand<NotesDto>, ITransactionalRequest;
