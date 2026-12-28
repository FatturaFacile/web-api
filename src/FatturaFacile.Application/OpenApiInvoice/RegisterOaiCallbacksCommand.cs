// <copyright file="RegisterOaiCallbacksCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Binds the callbacks of a company to its webhook.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Events">The events, every event of the country when <see langword="null"/>.</param>
/// <param name="RequestBaseUrl">The address under which the API was reached.</param>
public sealed record RegisterOaiCallbacksCommand(Guid Id, IReadOnlyList<string>? Events, string RequestBaseUrl) : IRequest<OaiConfigurationDto>;
