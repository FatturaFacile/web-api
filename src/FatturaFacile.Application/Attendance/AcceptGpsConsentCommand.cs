// <copyright file="AcceptGpsConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Records the consent of the caller to the position check at the punch (GDPR, art. 4 L. 300/1970).</summary>
public sealed record AcceptGpsConsentCommand : ICommand<ClockSettingsDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether the privacy notice is accepted.</summary>
    public Optional<bool?> Accepted { get; init; }
}
