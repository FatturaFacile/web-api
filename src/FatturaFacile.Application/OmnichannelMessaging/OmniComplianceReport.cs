// <copyright file="OmniComplianceReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The outcome of a compliance check.</summary>
/// <param name="Strategy">The rules applied.</param>
/// <param name="Decision">The verdict.</param>
/// <param name="OptedOut">Whether the customer opted out of the channel.</param>
public sealed record OmniComplianceReport(IOmniTelecomStrategy Strategy, OmniComplianceDecision Decision, bool OptedOut);
