// <copyright file="GetCmmsWorkOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Reads a work order.</summary>
/// <param name="Id">The work order.</param>
public sealed record GetCmmsWorkOrderQuery(Guid Id) : IRequest<CmmsWorkOrderSheetDto>;
