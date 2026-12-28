// <copyright file="SearchArchiveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Searches meetings, minutes and protocol.</summary>
/// <param name="Text">Text of title, agenda or subject.</param>
/// <param name="From">From this day.</param>
/// <param name="To">Up to this day.</param>
/// <param name="Body">Only this body.</param>
/// <param name="MemberId">Only meetings calling this member.</param>
public sealed record SearchArchiveQuery(string? Text, DateOnly? From, DateOnly? To, string? Body, Guid? MemberId) : IRequest<IReadOnlyList<ArchiveEntryDto>>;
