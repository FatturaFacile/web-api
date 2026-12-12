// <copyright file="OpenBankingSyncRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// One pull of the booked movements of a consented account, table "open_banking_sync_runs" (Laravel "OpenBankingSyncRun").
/// </summary>
public sealed class OpenBankingSyncRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a running pull.</summary>
    public const string Running = "running";

    /// <summary>The status of a completed pull.</summary>
    public const string Completed = "completed";

    /// <summary>The status of a failed pull.</summary>
    public const string Failed = "failed";

    /// <summary>The longest error text.</summary>
    public const int ErrorMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenBankingSyncRun"/> class.
    /// </summary>
    /// <param name="consentId">The consent.</param>
    /// <param name="driver">The provider driver.</param>
    /// <param name="fromDate">The first day.</param>
    /// <param name="toDate">The last day.</param>
    /// <param name="startedAt">When the pull starts.</param>
    public OpenBankingSyncRun(Guid consentId, string driver, DateOnly fromDate, DateOnly toDate, DateTime startedAt)
    {
        ConsentId = consentId;
        Driver = CatalogText.Required(driver, OpenBankingConsent.DriverMaxLength, nameof(driver));
        FromDate = fromDate;
        ToDate = toDate;
        StartedAt = startedAt;
        Status = Running;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenBankingSyncRun"/> class for the persistence layer.
    /// </summary>
    private OpenBankingSyncRun()
    {
        Driver = Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the consent.</summary>
    public Guid ConsentId { get; }

    /// <summary>Gets the provider driver.</summary>
    public string Driver { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the first day.</summary>
    public DateOnly FromDate { get; }

    /// <summary>Gets the last day.</summary>
    public DateOnly ToDate { get; }

    /// <summary>Gets the number of movements the provider gave.</summary>
    public int Fetched { get; private set; }

    /// <summary>Gets the number of movements stored.</summary>
    public int Imported { get; private set; }

    /// <summary>Gets the number of movements stored before.</summary>
    public int Duplicates { get; private set; }

    /// <summary>Gets the statement the movements are stored under.</summary>
    public Guid? BankStatementId { get; private set; }

    /// <summary>Gets why the pull failed.</summary>
    public string? Error { get; private set; }

    /// <summary>Gets when the pull started.</summary>
    public DateTime StartedAt { get; }

    /// <summary>Gets when the pull finished.</summary>
    public DateTime? FinishedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records a completed pull.</summary>
    /// <param name="fetched">The movements the provider gave.</param>
    /// <param name="imported">The movements stored.</param>
    /// <param name="bankStatementId">The statement, if any was stored.</param>
    /// <param name="at">When it finished.</param>
    public void Complete(int fetched, int imported, Guid? bankStatementId, DateTime at)
    {
        Fetched = fetched;
        Imported = imported;
        Duplicates = fetched - imported;
        BankStatementId = bankStatementId;
        Status = Completed;
        FinishedAt = at;
    }

    /// <summary>Records a failed pull.</summary>
    /// <param name="error">Why it failed.</param>
    /// <param name="at">When it finished.</param>
    public void Fail(string error, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(error);
        Error = error.Length <= ErrorMaxLength ? error : error[..ErrorMaxLength];
        Status = Failed;
        FinishedAt = at;
    }
}
