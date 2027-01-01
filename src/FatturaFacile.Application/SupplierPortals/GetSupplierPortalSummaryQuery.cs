// <copyright file="GetSupplierPortalSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The figures of the supplier portal.</summary>
public sealed record GetSupplierPortalSummaryQuery : IRequest<SupplierPortalSummaryDto>;
