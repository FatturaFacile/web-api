// <copyright file="CaptureScheduledVendorRatingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The daily rating of every supplier with something to rate.</summary>
public sealed record CaptureScheduledVendorRatingsCommand : IRequest<int>;
