// <copyright file="BulkApproveTransferSuggestionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The bulk approve transfer suggestions command.</summary>
/// <param name="Ids">The ids.</param>
public sealed record BulkApproveTransferSuggestionsCommand(IReadOnlyList<Guid>? Ids) : ICommand<BulkApprovalDto>, ITransactionalRequest;
