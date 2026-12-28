// <copyright file="ListDueOaiTransmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the invoices of the tenant, in every company, that the transmission worker has to handle now.</summary>
public sealed record ListDueOaiTransmissionsQuery : IRequest<IReadOnlyList<Guid>>;
