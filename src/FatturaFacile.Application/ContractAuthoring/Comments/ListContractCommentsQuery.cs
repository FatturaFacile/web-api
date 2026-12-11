// <copyright file="ListContractCommentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Comments;

/// <summary>
/// Lists the review comments of a version of a contract text, the oldest first.
/// </summary>
/// <param name="VersionId">The document version.</param>
public sealed record ListContractCommentsQuery(Guid VersionId) : IQuery<IReadOnlyList<ContractCommentDto>>;
