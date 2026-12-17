// <copyright file="ObsoleteRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Retires a released revision without a successor.</summary>
/// <param name="Id">The revision.</param>
public sealed record ObsoleteRevisionCommand(Guid Id) : ICommand<RevisionDto>, ITransactionalRequest;
