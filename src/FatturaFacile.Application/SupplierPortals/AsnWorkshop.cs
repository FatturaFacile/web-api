// <copyright file="AsnWorkshop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// What the supplier's notice handlers work with.
/// </summary>
/// <param name="Store">The notices.</param>
/// <param name="Orders">The order repositories.</param>
/// <param name="Reader">Reads the notices.</param>
/// <param name="Writer">Writes the drafts.</param>
public sealed record AsnWorkshop(AsnStore Store, OrderCollaborationStore Orders, AsnReader Reader, AsnWriter Writer);
