// <copyright file="RunCrmAutomationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Runs the due steps of the active company.</summary>
public sealed record RunCrmAutomationCommand : ICommand<CrmAutomationRunDto>;
