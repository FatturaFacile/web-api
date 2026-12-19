// <copyright file="ListApprovalTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the approval templates by name with their steps.</summary>
/// <param name="ActiveOnly">True to keep the templates that can start a request.</param>
public sealed record ListApprovalTemplatesQuery(bool ActiveOnly) : IRequest<IReadOnlyList<DmsApprovalTemplateDto>>;
