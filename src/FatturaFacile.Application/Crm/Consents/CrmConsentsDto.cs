// <copyright file="CrmConsentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>The consents of a contact or lead.</summary>
/// <param name="Effective">The state per channel and purpose.</param>
/// <param name="History">Every record, newest first.</param>
public sealed record CrmConsentsDto(IReadOnlyList<CrmConsentStateDto> Effective, IReadOnlyList<CrmConsentDto> History);
