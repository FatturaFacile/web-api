// <copyright file="DashboardAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The health of a mailbox.
/// </summary>
/// <param name="Id">The mailbox.</param>
/// <param name="Name">The name.</param>
/// <param name="ProviderType">The provider type.</param>
/// <param name="ConnectionStatus">The connection status.</param>
/// <param name="LastSyncAt">The last read.</param>
public sealed record DashboardAccountDto(Guid Id, string Name, string ProviderType, string ConnectionStatus, DateTime? LastSyncAt);
