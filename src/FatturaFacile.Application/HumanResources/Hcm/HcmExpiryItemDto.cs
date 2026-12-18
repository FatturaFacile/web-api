// <copyright file="HcmExpiryItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>Something that expires: a contract, a probation, a work permit or a certificate.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="EmployeeName">The name of the employee.</param>
/// <param name="Reference">What expires (a contract number, a permit type, a certificate code).</param>
/// <param name="ExpiresOn">The day it expires.</param>
/// <param name="DaysRemaining">The days left; negative when it has expired.</param>
/// <param name="Status">Expiring or expired.</param>
public sealed record HcmExpiryItemDto(Guid? EmployeeId, string? EmployeeName, string? Reference, DateOnly ExpiresOn, int DaysRemaining, string Status);
