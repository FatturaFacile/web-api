// <copyright file="GetSequenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Gets a sequence.</summary>
/// <param name="Id">The sequence.</param>
public sealed record GetSequenceQuery(Guid Id) : IQuery<SectionalSequenceDto>;
