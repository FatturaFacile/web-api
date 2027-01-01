// <copyright file="DockSchedulingWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

public sealed record DockSchedulingWorld(Guid TenantId, Guid WarehouseId, string Owner, string Operator, string Reader, string Foreign);
