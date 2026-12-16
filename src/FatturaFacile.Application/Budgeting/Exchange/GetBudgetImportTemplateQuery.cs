// <copyright file="GetBudgetImportTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>The template of the import of a version.</summary>
/// <param name="VersionId">The version.</param>
public sealed record GetBudgetImportTemplateQuery(Guid VersionId) : IQuery<BudgetFileDto>;
