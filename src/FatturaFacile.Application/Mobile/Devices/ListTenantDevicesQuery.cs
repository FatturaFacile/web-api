// <copyright file="ListTenantDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Administrators: lists the devices of the company, optionally of one user, the most recently active first (Laravel
/// "MobileDeviceController@adminIndex").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="UserId">The user whose devices to list, as it was sent.</param>
public sealed record ListTenantDevicesQuery(GridRequest Grid, string? UserId) : IQuery<GridResult<MobileDeviceDto>>;
