// <copyright file="ListJournalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Searches the personal data journal.</summary>
/// <param name="From">The start.</param>
/// <param name="To">The end.</param>
/// <param name="EntityType">The kind of subject.</param>
/// <param name="ActorUserId">Who acted.</param>
/// <param name="Action">The operation.</param>
/// <param name="Paging">The page.</param>
public sealed record ListJournalQuery(string? From, string? To, string? EntityType, string? ActorUserId, string? Action, SiemPaging Paging) : IRequest<GridPagedResult<JournalEntryDto>>;
