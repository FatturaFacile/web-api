// <copyright file="AdventureParksWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A park with people of every role and a foreign tenant.
/// </summary>
/// <param name="Tenant">The tenant of the park.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="ManagerEmail">A manager.</param>
/// <param name="OperatorEmail">A dressing desk operator.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="MemberEmail">A member without access to the module.</param>
/// <param name="DeniedEmail">A manager whose access to the module is denied.</param>
/// <param name="GrantedEmail">A member granted "adventure_parks.write".</param>
/// <param name="ForeignOwnerEmail">The owner of the other tenant.</param>
public sealed record AdventureParksWorld(
    Guid Tenant,
    Guid Foreign,
    string OwnerEmail,
    string ManagerEmail,
    string OperatorEmail,
    string ReaderEmail,
    string MemberEmail,
    string DeniedEmail,
    string GrantedEmail,
    string ForeignOwnerEmail);
