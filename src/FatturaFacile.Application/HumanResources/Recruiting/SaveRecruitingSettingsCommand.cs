// <copyright file="SaveRecruitingSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Sets the days an ended application is kept.</summary>
public sealed record SaveRecruitingSettingsCommand : ICommand<RecruitingSettingDto>, ITransactionalRequest
{
    /// <summary>Gets the days an ended application is kept, from 1 to 3650.</summary>
    public Optional<int?> RetentionDays { get; init; }
}
