// <copyright file="ListPortalDeliveryNotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Lists delivery notes belonging to the signed-in portal customer.
/// </summary>
/// <param name="BearerToken">The portal bearer session token.</param>
/// <param name="Grid">The grid query parameters.</param>
public sealed record ListPortalDeliveryNotesQuery(
    string? BearerToken,
    GridRequest Grid) : IRequest<GridResult<PortalDeliveryNoteDto>>;
