// <copyright file="RecalculateSupplierRisksCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Recalculates every risk flag; returns how many suppliers were evaluated.</summary>
public sealed record RecalculateSupplierRisksCommand : IRequest<int>;
