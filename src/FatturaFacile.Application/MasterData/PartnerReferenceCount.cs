// <copyright file="PartnerReferenceCount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The rows of one table column that point to a partner.</summary>
/// <param name="PartnerId">The partner.</param>
/// <param name="Table">The table.</param>
/// <param name="Column">The column.</param>
/// <param name="Count">The rows.</param>
public sealed record PartnerReferenceCount(Guid PartnerId, string Table, string Column, int Count);
