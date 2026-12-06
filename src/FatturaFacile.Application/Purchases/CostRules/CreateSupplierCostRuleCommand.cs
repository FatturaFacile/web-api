// <copyright file="CreateSupplierCostRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Creates a supplier cost rule ("POST /api/v1/purchases/cost-rules"), applied to the documents received from now on.
/// </summary>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="Keyword">The keyword a line description has to contain, or <see langword="null"/> for every line.</param>
/// <param name="CostAccountId">The cost account of the chart of accounts.</param>
public sealed record CreateSupplierCostRuleCommand(Guid? SupplierId, string? Keyword, Guid? CostAccountId) : ICommand<SupplierCostRuleDto>, ITransactionalRequest;
