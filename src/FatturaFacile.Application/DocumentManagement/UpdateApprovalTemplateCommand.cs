// <copyright file="UpdateApprovalTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Changes an approval template; a field that is not sent keeps its value (owners and administrators).</summary>
/// <param name="Id">The template.</param>
/// <param name="Name">The name, when sent.</param>
/// <param name="DocumentType">The type of document, when sent; null clears it.</param>
/// <param name="IsActive">Whether the route can start a request, when sent.</param>
/// <param name="Steps">The steps in order, when sent; they replace the route and cannot change while a request is pending.</param>
public sealed record UpdateApprovalTemplateCommand(
    Guid Id,
    Optional<string?> Name,
    Optional<string?> DocumentType,
    bool? IsActive,
    IReadOnlyList<DmsApprovalStepInput>? Steps)
    : ICommand<DmsApprovalTemplateDto>, ITransactionalRequest;
