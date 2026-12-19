// <copyright file="ImportBudgetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Cells;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Handles <see cref="ImportBudgetCommand"/>: the whole file is checked first and written all or nothing.</summary>
/// <param name="store">The draft versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="projects">The projects.</param>
/// <param name="imports">The imports.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="translator">The translator.</param>
/// <param name="actor">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ImportBudgetCommandHandler(
    BudgetLineStore store,
    IRepository<BudgetLine> lines,
    IRepository<LedgerAccount> accounts,
    IRepository<CostCenter> costCenters,
    IProjectLookup projects,
    IRepository<BudgetImport> imports,
    BudgetAuditTrail audit,
    ITranslator translator,
    ICurrentUserService actor,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ImportBudgetCommand, BudgetImportDto>
{
    private const int MaxStoredErrors = 500;

    /// <inheritdoc/>
    public Task<BudgetImportDto> Handle(ImportBudgetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<BudgetSheetRow> Read(ImportBudgetCommand request)
    {
        // One row for the header and one more to see that there are too many.
        const int Limit = BudgetImportFile.MaxRows + 2;
        var content = request.Content!.Value;
        IReadOnlyList<BudgetSheetRow> rows;
        try
        {
            rows = string.Equals(request.Format, "xlsx", StringComparison.Ordinal) ? BudgetXlsxReader.Read(content, Limit) : BudgetCsvReader.Read(content.Span, Limit);
        }
        catch (InvalidDataException)
        {
            throw BudgetErrors.ImportUnreadable();
        }

        return rows.Count switch
        {
            0 => throw BudgetErrors.ImportEmpty(),
            > BudgetImportFile.MaxRows + 1 => throw BudgetErrors.ImportTooManyRows(BudgetImportFile.MaxRows),
            _ => rows,
        };
    }

    private static Dictionary<string, Guid> ByCode(IEnumerable<(string Code, Guid Id)> rows)
    {
        var map = new Dictionary<string, Guid>(StringComparer.Ordinal);
        foreach (var (code, id) in rows)
        {
            _ = map.TryAdd(code, id);
        }

        return map;
    }

    private async Task<BudgetImportCodes> CodesAsync(BudgetSheetRow header, IReadOnlyList<BudgetSheetRow> rows, CancellationToken cancellationToken)
    {
        var columns = BudgetImportParser.Columns(header);
        string[] Used(string column) => [.. rows.Select(r => BudgetImportParser.Value(r, columns, column)).Where(c => c.Length > 0).Distinct(StringComparer.Ordinal)];
        var accountCodes = Used(BudgetImportFile.AccountCode);
        var centerCodes = Used(BudgetImportFile.CostCenterCode);
        var foundAccounts = await accounts.ListAsync(a => accountCodes.Contains(a.AccountCode), cancellationToken).ConfigureAwait(false);
        var foundCenters = await costCenters.ListAsync(c => centerCodes.Contains(c.Code), cancellationToken).ConfigureAwait(false);
        return new BudgetImportCodes(
            ByCode(foundAccounts.Select(a => (a.AccountCode, a.Id))),
            ByCode(foundCenters.Select(c => (c.Code, c.Id))),
            await projects.IdsByNumberAsync(Used(BudgetImportFile.ProjectNumber), cancellationToken).ConfigureAwait(false));
    }

    private async Task WriteAsync(BudgetVersion version, IReadOnlyList<BudgetImportCell> cells, bool replace, CancellationToken cancellationToken)
    {
        var sheet = await BudgetLineSheet.LoadAsync(lines, version.Id, cancellationToken).ConfigureAwait(false);
        if (replace)
        {
            sheet.ReleaseAll();
        }

        var slots = BudgetGridSlots.Of(version);
        foreach (var cell in cells)
        {
            var values = new BudgetGridCellValues(cell.Amount, cell.Quantity, cell.UnitPrice, cell.Notes);
            _ = await BudgetGridWriter.WriteAsync(sheet, slots[cell.Slot - 1], cell.Key, values, cancellationToken).ConfigureAwait(false);
        }

        sheet.RemoveReleased();
    }

    private async Task<List<BudgetImportErrorDto>> TranslateAsync(IReadOnlyList<BudgetImportIssue> issues, CancellationToken cancellationToken)
    {
        var errors = new List<BudgetImportErrorDto>();
        foreach (var issue in issues.Take(MaxStoredErrors))
        {
            var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["value"] = issue.Value };
            var message = await translator.TranslateAsync("budgetingApi.import." + issue.Key, locale: null, parameters, cancellationToken).ConfigureAwait(false)
                ?? issue.Fallback.Replace(":value", issue.Value, StringComparison.Ordinal);
            errors.Add(new BudgetImportErrorDto(issue.Row, issue.Field, message));
        }

        return errors;
    }

    private async Task<BudgetImportDto> HandleCoreAsync(ImportBudgetCommand request, CancellationToken cancellationToken)
    {
        var version = await store.OpenDraftAsync(request.VersionId, cancellationToken).ConfigureAwait(false);
        var sheet = Read(request);
        BudgetSheetRow[] rows = [.. sheet.Skip(1)];
        var codes = await CodesAsync(sheet[0], rows, cancellationToken).ConfigureAwait(false);
        var (cells, issues) = BudgetImportParser.Parse(sheet[0], rows, codes, BudgetGridSlots.Of(version).Count);
        var mode = string.IsNullOrEmpty(request.Mode) ? BudgetImportModes.Merge : request.Mode;
        var validateOnly = string.Equals(request.ValidateOnly, "1", StringComparison.Ordinal) || string.Equals(request.ValidateOnly, "true", StringComparison.OrdinalIgnoreCase);
        var status = BudgetImportStatuses.Imported;
        if (issues.Count > 0)
        {
            status = BudgetImportStatuses.Failed;
        }
        else if (validateOnly)
        {
            status = BudgetImportStatuses.Validated;
        }

        if (string.Equals(status, BudgetImportStatuses.Imported, StringComparison.Ordinal))
        {
            await WriteAsync(version, cells, string.Equals(mode, BudgetImportModes.Replace, StringComparison.Ordinal), cancellationToken).ConfigureAwait(false);
        }

        var errors = await TranslateAsync(issues, cancellationToken).ConfigureAwait(false);
        var name = Path.GetFileName(request.FileName)!;
        var import = new BudgetImport
        {
            VersionId = version.Id,
            FileName = name[..Math.Min(name.Length, 255)],
            Format = request.Format!,
            Mode = mode,
            Status = status,
            TotalRows = rows.Length,
            ImportedRows = string.Equals(status, BudgetImportStatuses.Imported, StringComparison.Ordinal) ? cells.Count : 0,
            ErrorRows = issues.Select(i => i.Row).Distinct().Count(),
            ErrorsJson = errors.Count == 0 ? null : JsonSerializer.Serialize(errors),
            UserId = actor.UserId,
        };
        await imports.AddAsync(import, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["import_id"] = import.Id, ["status"] = status, ["rows"] = rows.Length, ["mode"] = mode };
        await audit.RecordAsync(version.Id, "import", new BudgetAuditDetails { Payload = payload }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetImportDto>(import);
    }
}
