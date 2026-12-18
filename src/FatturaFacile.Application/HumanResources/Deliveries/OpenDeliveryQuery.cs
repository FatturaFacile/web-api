// <copyright file="OpenDeliveryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>Reads the file of a delivered document and records the proof of the access.</summary>
/// <param name="Id">The delivery.</param>
/// <param name="Action">Viewed or downloaded.</param>
/// <param name="IpAddress">The address of the client.</param>
/// <param name="UserAgent">The user agent of the client.</param>
public sealed record OpenDeliveryQuery(Guid Id, string Action, string? IpAddress, string? UserAgent) : IRequest<EmployeeDocumentContent>;
