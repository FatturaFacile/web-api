// <copyright file="DeleteMemberDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Deletes a document of a person.</summary>
/// <param name="Id">The document.</param>
public sealed record DeleteMemberDocumentCommand(Guid Id) : IRequest;
