// <copyright file="PublicProposalCommentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// A comment on the public proposal.
/// </summary>
/// <param name="AuthorType">Who wrote it: "customer" or "user".</param>
/// <param name="AuthorName">The name of the author.</param>
/// <param name="Body">The text.</param>
/// <param name="CreatedAt">When it was written.</param>
public sealed record PublicProposalCommentDto(string AuthorType, string? AuthorName, string Body, DateTime? CreatedAt);
