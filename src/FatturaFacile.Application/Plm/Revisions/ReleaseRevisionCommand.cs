// <copyright file="ReleaseRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Releases the first revision of an item.</summary>
/// <param name="Id">The revision.</param>
public sealed record ReleaseRevisionCommand(Guid Id) : ICommand<RevisionDto>, ITransactionalRequest;
