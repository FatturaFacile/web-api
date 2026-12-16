// <copyright file="CreateOfficeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Adds an enforcement office.</summary>
public sealed record CreateOfficeCommand : OfficeFields, ICommand<EnforcementOfficeDto>, ITransactionalRequest;
