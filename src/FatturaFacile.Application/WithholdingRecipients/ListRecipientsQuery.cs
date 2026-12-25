// <copyright file="ListRecipientsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Lists the recipients by name.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRecipientsQuery(GridRequest Grid) : IRequest<GridResult<RecipientDto>>;
