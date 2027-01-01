// <copyright file="RecordSupplierCheckCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Records the outcome of a verification.</summary>
/// <param name="Input">The data.</param>
public sealed record RecordSupplierCheckCommand(SupplierCheckInput Input) : IRequest<SupplierCheckDto>;
