// <copyright file="ListEmailBlacklistQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Lists the suppression list of the active company (its own entries and the global ones), newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListEmailBlacklistQuery(GridRequest Grid) : IQuery<GridResult<EmailBlacklistEntryDto>>;
