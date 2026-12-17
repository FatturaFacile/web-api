// <copyright file="CreateDepartmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Creates a department.</summary>
public sealed record CreateDepartmentCommand : DepartmentFields, ICommand<DepartmentDto>, ITransactionalRequest;
