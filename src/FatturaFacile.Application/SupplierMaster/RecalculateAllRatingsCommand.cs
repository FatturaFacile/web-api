// <copyright file="RecalculateAllRatingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Recalculates every supplier; returns the number rated.</summary>
public sealed record RecalculateAllRatingsCommand : IRequest<int>;
