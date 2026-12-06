// <copyright file="ListDocumentTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Lists the document templates of the tenant ("GET /api/v1/settings/document-templates"), ordered by document type.
/// </summary>
public sealed record ListDocumentTemplatesQuery : IQuery<IReadOnlyList<DocumentTemplateDto>>;
