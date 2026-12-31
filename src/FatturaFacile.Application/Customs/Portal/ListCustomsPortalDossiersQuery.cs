// <copyright file="ListCustomsPortalDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using MediatR;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Lists the shipments of the customer of a magic link, newest first.</summary>
/// <param name="Token">The secret of the link.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Client">Who calls.</param>
public sealed record ListCustomsPortalDossiersQuery(string Token, GridRequest Grid, PortalClientInfo Client)
    : IRequest<GridResult<CustomsPortalDossierDto>>;
