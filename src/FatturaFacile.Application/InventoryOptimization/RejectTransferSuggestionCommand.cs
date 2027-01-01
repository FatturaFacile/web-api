// <copyright file="RejectTransferSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The reject transfer suggestion command.</summary>
/// <param name="Id">The id.</param>
/// <param name="Reason">The reason.</param>
public sealed record RejectTransferSuggestionCommand(Guid Id, string? Reason) : ICommand<TransferSuggestionDto>, ITransactionalRequest;
