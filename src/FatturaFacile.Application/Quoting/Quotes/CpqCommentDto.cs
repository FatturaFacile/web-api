// <copyright file="CpqCommentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// A comment on a quote.
/// </summary>
/// <param name="AuthorType">The author type.</param>
/// <param name="AuthorName">The author name.</param>
/// <param name="Body">The text.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record CpqCommentDto(string AuthorType, string? AuthorName, string Body, DateTime? CreatedAt);
