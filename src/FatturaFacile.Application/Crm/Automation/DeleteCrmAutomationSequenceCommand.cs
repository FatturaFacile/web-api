// <copyright file="DeleteCrmAutomationSequenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Deletes a sequence without active enrolments.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmAutomationSequenceCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
