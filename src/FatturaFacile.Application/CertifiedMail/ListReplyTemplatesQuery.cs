// <copyright file="ListReplyTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Lists the system templates and those of the company.</summary>
/// <param name="Jurisdiction">Only this jurisdiction.</param>
/// <param name="Locale">Only this language.</param>
/// <param name="Category">Only templates answering this act category.</param>
/// <param name="IncludeInactive">Also the templates switched off.</param>
public sealed record ListReplyTemplatesQuery(string? Jurisdiction, string? Locale, string? Category, bool IncludeInactive)
    : IRequest<IReadOnlyList<ReplyTemplateDto>>;
