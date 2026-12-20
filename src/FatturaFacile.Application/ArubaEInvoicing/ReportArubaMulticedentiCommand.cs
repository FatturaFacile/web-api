// <copyright file="ReportArubaMulticedentiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Asks Aruba for the usage report of the companies of the account and keeps it on them (owners and administrators).</summary>
public sealed record ReportArubaMulticedentiCommand : ICommand<ArubaMulticedentiReportDto>, ITransactionalRequest;
