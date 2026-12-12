// <copyright file="DeleteScannerProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Removes a scanner profile that no device uses ("DELETE /api/v1/wms/scanner-profiles/{id}"): a soft delete.
/// </summary>
/// <param name="ScannerProfileId">The profile.</param>
public sealed record DeleteScannerProfileCommand(Guid ScannerProfileId) : ICommand<Unit>, ITransactionalRequest;
