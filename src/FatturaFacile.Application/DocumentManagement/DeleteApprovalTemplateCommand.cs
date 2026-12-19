// <copyright file="DeleteApprovalTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Deletes an approval template that has no pending request; finished requests keep the template name (owners and administrators).</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteApprovalTemplateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
