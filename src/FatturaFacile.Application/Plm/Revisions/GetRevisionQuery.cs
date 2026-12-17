// <copyright file="GetRevisionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Reads a revision.</summary>
/// <param name="Id">The revision.</param>
public sealed record GetRevisionQuery(Guid Id) : IQuery<RevisionDto>;
