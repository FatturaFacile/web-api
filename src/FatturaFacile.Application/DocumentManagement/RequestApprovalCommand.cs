// <copyright file="RequestApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Asks for the approval of the current version of a document along the route of a template.</summary>
/// <param name="DocumentId">The document.</param>
/// <param name="TemplateId">The approval template.</param>
/// <param name="Note">The note for the approvers.</param>
public sealed record RequestApprovalCommand(Guid DocumentId, Guid? TemplateId, string? Note) : ICommand<DmsApprovalRequestDto>, ITransactionalRequest;
