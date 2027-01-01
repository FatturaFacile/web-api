// <copyright file="DeleteCrmLeadSourceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Deletes a lead source.</summary>
/// <param name="Id">The source.</param>
public sealed record DeleteCrmLeadSourceCommand(Guid Id) : ICommand<Unit>;
