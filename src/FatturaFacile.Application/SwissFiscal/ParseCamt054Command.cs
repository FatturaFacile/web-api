// <copyright file="ParseCamt054Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Reads the entries of a camt.054 notification. Nothing is stored.
/// </summary>
/// <param name="Xml">The XML text.</param>
public sealed record ParseCamt054Command(string? Xml) : IRequest<IReadOnlyList<Camt054EntryDto>>;
