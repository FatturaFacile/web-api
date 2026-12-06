// <copyright file="ExportPrivacyRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Privacy.Compliance.Subjects;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Produces the zip export of an access or portability request ("GET /api/v1/settings/privacy/data-subject-requests/{id}/export").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="IpAddress">The IP address of the caller, written to the sensitive access log.</param>
public sealed record ExportPrivacyRequestCommand(Guid Id, string? IpAddress) : ICommand<PrivacyExportFile>, ITransactionalRequest;
