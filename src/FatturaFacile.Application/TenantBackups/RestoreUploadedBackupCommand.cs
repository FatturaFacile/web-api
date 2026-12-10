// <copyright file="RestoreUploadedBackupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Restores the tenant from a ZIP the user uploads, such as a backup downloaded earlier (Laravel "TenantBackupController::restoreUpload").
/// </summary>
/// <param name="Content">The ZIP, or <see langword="null"/> when no valid file was sent.</param>
public sealed record RestoreUploadedBackupCommand(ReadOnlyMemory<byte>? Content) : ICommand<TenantRestoreSummary>;
