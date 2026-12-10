// <copyright file="RecordReportOpenCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Records that the recipient opened a report mail (the tracking pixel was loaded); an unknown delivery is ignored.
/// </summary>
/// <param name="DeliveryId">The delivery.</param>
public sealed record RecordReportOpenCommand(Guid DeliveryId) : ICommand<Unit>, ITransactionalRequest;
