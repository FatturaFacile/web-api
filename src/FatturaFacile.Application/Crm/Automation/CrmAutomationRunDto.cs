// <copyright file="CrmAutomationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>The result of a run.</summary>
/// <param name="Handled">How many enrolments were handled.</param>
public sealed record CrmAutomationRunDto(int Handled);
