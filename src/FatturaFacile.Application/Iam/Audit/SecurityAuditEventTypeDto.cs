// <copyright file="SecurityAuditEventTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// An event type of the security audit trail.
/// </summary>
/// <param name="EventType">The event type.</param>
/// <param name="Category">The category.</param>
/// <param name="TranslationKey">The translation key of its label.</param>
public sealed record SecurityAuditEventTypeDto(string EventType, string Category, string TranslationKey);
