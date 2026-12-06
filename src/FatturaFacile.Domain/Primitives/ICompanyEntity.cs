// <copyright file="ICompanyEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Entity isolated per legal entity (column "company_id"; Laravel "BelongsToCompany").
/// </summary>
/// <remarks>
/// With an active company the company query filter shows the rows of that company plus the rows without company;
/// with a set of allowed companies it shows the rows of those companies plus the rows without company; otherwise
/// it does not restrict. On creation the active company is stamped when the entity has none.
/// </remarks>
public interface ICompanyEntity
{
    /// <summary>
    /// Gets the owning company, or <see langword="null"/> when the row is shared by every company of the tenant.
    /// </summary>
    public Guid? CompanyId { get; }

    /// <summary>
    /// Assigns the owning company.
    /// </summary>
    /// <param name="companyId">The company, or <see langword="null"/> to share the row across companies.</param>
    public void AssignCompany(Guid? companyId);
}
