// <copyright file="RenderReplyTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Fills a template in with the data of a message.</summary>
/// <param name="Id">The template.</param>
/// <param name="MessageId">The message.</param>
public sealed record RenderReplyTemplateQuery(Guid Id, Guid? MessageId) : IRequest<RenderedTemplateDto>;
