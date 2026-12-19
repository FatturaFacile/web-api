// <copyright file="CreateApprovalTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Creates an approval template with 1 to 10 ordered steps (owners and administrators).</summary>
/// <param name="Name">The name.</param>
/// <param name="DocumentType">The type of document the route is meant for.</param>
/// <param name="IsActive">Whether the route can start a request; true when not sent.</param>
/// <param name="Steps">The steps in order.</param>
public sealed record CreateApprovalTemplateCommand(string? Name, string? DocumentType, bool? IsActive, IReadOnlyList<DmsApprovalStepInput>? Steps)
    : ICommand<DmsApprovalTemplateDto>, ITransactionalRequest;
