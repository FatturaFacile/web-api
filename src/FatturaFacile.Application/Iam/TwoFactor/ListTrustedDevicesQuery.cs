// <copyright file="ListTrustedDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Lists the unexpired trusted devices of the signed-in user, most recently trusted first.
/// </summary>
public sealed record ListTrustedDevicesQuery : IQuery<IReadOnlyList<TrustedDeviceDto>>;
