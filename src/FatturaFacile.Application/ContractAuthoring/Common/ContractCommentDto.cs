// <copyright file="ContractCommentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A review comment on a document version as the API returns it (Laravel "ContractCommentResource").
/// </summary>
/// <param name="Id">The comment.</param>
/// <param name="DocumentVersionId">The document version.</param>
/// <param name="AuthorId">The author.</param>
/// <param name="LineNumber">The line the comment is anchored to.</param>
/// <param name="Body">The text.</param>
/// <param name="Status">The state: open or resolved.</param>
/// <param name="ResolvedBy">The user who resolved it.</param>
/// <param name="ResolvedAt">When it was resolved.</param>
/// <param name="CreatedAt">When it was written.</param>
public sealed record ContractCommentDto(
    Guid Id,
    Guid DocumentVersionId,
    Guid? AuthorId,
    int? LineNumber,
    string Body,
    string Status,
    Guid? ResolvedBy,
    DateTime? ResolvedAt,
    DateTime? CreatedAt);
