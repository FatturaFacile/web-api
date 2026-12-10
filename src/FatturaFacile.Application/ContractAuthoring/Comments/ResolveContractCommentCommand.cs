// <copyright file="ResolveContractCommentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Marks a review comment as resolved.
/// </summary>
/// <param name="Id">The comment.</param>
public sealed record ResolveContractCommentCommand(Guid Id) : ICommand<ContractCommentDto>, ITransactionalRequest;
