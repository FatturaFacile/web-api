// <copyright file="StartImpersonationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>The body that starts an impersonation.</summary>
/// <param name="ConsentReference">Where the consent of the member is recorded.</param>
/// <param name="TtlMinutes">The duration, 1 to 30 minutes; 30 when omitted.</param>
public sealed record StartImpersonationInput(string? ConsentReference, int? TtlMinutes);
