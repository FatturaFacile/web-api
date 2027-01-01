// <copyright file="RegistryMeta.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The paging of the registry.</summary>
/// <param name="CurrentPage">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Total">The rows.</param>
/// <param name="LastPage">The last page.</param>
public sealed record RegistryMeta(int CurrentPage, int PerPage, int Total, int LastPage);
