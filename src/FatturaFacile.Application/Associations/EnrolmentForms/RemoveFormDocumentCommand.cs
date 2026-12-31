// <copyright file="RemoveFormDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Removes a document from a form.</summary>
/// <param name="Id">The document.</param>
public sealed record RemoveFormDocumentCommand(
    Guid Id) : IRequest;
