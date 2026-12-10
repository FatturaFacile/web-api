// <copyright file="MobileApprovalOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The step after a decision.
/// </summary>
/// <param name="StepId">The step.</param>
/// <param name="Status">The status of the step.</param>
public sealed record MobileApprovalOutcome(Guid StepId, string Status);
