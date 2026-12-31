// <copyright file="ListAccessDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Lists the readers.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListAccessDevicesQuery(GridRequest Grid) : IRequest<GridResult<AccessDeviceDto>>;
