// <copyright file="DeleteDocumentTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Removes the template of a document type ("DELETE /api/v1/settings/document-templates/{type}"); removing a type
/// without a template is not an error (Laravel "where(...)->delete()").
/// </summary>
/// <param name="DocumentType">The document type.</param>
public sealed record DeleteDocumentTemplateCommand(string DocumentType) : ICommand<bool>, ITransactionalRequest;
