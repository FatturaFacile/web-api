// <copyright file="AgentCommissionsWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A company with people of every role, three sales representatives and a product category, and a foreign company.
/// </summary>
/// <param name="Tenant">The company.</param>
/// <param name="Foreign">The other company.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="SalesEmail">A sales manager.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="MemberEmail">A member without access to the module.</param>
/// <param name="DeniedEmail">A sales manager whose access to the module is denied.</param>
/// <param name="GrantedEmail">A member granted "agent_commissions.write".</param>
/// <param name="ForeignOwnerEmail">The owner of the other company.</param>
/// <param name="Anna">The sales representative Anna, at 7.5 percent.</param>
/// <param name="Bruno">The sales representative Bruno, at 7.5 percent.</param>
/// <param name="Carla">The sales representative Carla, at 3 percent.</param>
/// <param name="ForeignRepresentative">A sales representative of the other company.</param>
/// <param name="Category">A product category of the company.</param>
public sealed record AgentCommissionsWorld(
    Guid Tenant,
    Guid Foreign,
    string OwnerEmail,
    string SalesEmail,
    string ReaderEmail,
    string MemberEmail,
    string DeniedEmail,
    string GrantedEmail,
    string ForeignOwnerEmail,
    Guid Anna,
    Guid Bruno,
    Guid Carla,
    Guid ForeignRepresentative,
    Guid Category);
