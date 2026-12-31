// <copyright file="ChainVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The verification of both chains.</summary>
public sealed record ChainVerificationDto
{
    /// <summary>Gets the access audit log.</summary>
    public ChainStatusDto? AccessLog { get; init; }

    /// <summary>Gets the personal data journal.</summary>
    public ChainStatusDto? PersonalDataJournal { get; init; }
}
