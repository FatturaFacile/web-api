// <copyright file="RegistryPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A page of the registry.</summary>
/// <param name="Data">The rows.</param>
/// <param name="Meta">The paging.</param>
public sealed record RegistryPage(IReadOnlyList<RegistryRow> Data, RegistryMeta Meta);
