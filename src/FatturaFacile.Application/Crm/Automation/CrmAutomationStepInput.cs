// <copyright file="CrmAutomationStepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>A step sent by the client.</summary>
/// <param name="StepType">The kind.</param>
/// <param name="DelayDays">The days counted from the previous step.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Body">The body.</param>
public sealed record CrmAutomationStepInput(string? StepType, int? DelayDays, string? Subject, string? Body);
