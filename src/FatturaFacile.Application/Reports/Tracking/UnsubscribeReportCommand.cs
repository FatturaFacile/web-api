// <copyright file="UnsubscribeReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Unsubscribes the owner of a preference from the scheduled reports (the one-click link of the mail): the report is switched
/// off and the address is put on the suppression list of the company.
/// </summary>
/// <param name="PreferenceId">The preference.</param>
public sealed record UnsubscribeReportCommand(Guid PreferenceId) : ICommand<UnsubscribedDto>, ITransactionalRequest;
