// <copyright file="RecalculateAllVendorRatingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Rates every supplier now.</summary>
public sealed record RecalculateAllVendorRatingsCommand : IRequest<int>;
