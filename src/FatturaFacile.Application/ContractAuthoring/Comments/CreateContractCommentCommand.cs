// <copyright file="CreateContractCommentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Adds a review comment to a version of a contract text, optionally anchored to a line.
/// </summary>
/// <param name="VersionId">The document version.</param>
/// <param name="Body">The text of the comment.</param>
/// <param name="LineNumber">The line the comment is anchored to, or null.</param>
public sealed record CreateContractCommentCommand(Guid VersionId, string? Body, int? LineNumber) : ICommand<ContractCommentDto>, ITransactionalRequest;
