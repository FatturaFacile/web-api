// <copyright file="ApproveTransferSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The approve transfer suggestion command.</summary>
/// <param name="Id">The id.</param>
public sealed record ApproveTransferSuggestionCommand(Guid Id) : ICommand<TransferSuggestionDto>, ITransactionalRequest;
