// <copyright file="RecordReportClickCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Records that the recipient followed a link of a report mail and gives the address to redirect to; an unknown delivery is
/// ignored.
/// </summary>
/// <param name="DeliveryId">The delivery.</param>
/// <param name="Target">The requested page of the web application, or null.</param>
public sealed record RecordReportClickCommand(Guid DeliveryId, string? Target) : ICommand<string>, ITransactionalRequest;
