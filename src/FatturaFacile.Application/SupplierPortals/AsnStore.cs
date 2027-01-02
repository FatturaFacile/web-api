// <copyright file="AsnStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The repositories of the shipping notices.
/// </summary>
/// <param name="Asns">The notices.</param>
/// <param name="Lines">The notice lines.</param>
/// <param name="Units">The logistic units.</param>
/// <param name="UnitLines">The packed quantities.</param>
public sealed record AsnStore(
    IRepository<SupplierAsn> Asns,
    IRepository<SupplierAsnLine> Lines,
    IRepository<SupplierAsnUnit> Units,
    IRepository<SupplierAsnUnitLine> UnitLines);
