// <copyright file="GenerateStatutoryDocumentsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Writes and stores the deposit documents of a dossier.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Kinds">The documents.</param>
/// <param name="Meeting">The meeting of the minutes.</param>
public sealed record GenerateStatutoryDocumentsCommand(Guid Id, IReadOnlyList<string> Kinds, MeetingDetails Meeting)
    : ICommand<PackageBundleDto>, ITransactionalRequest;
