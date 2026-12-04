<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;

/**
 * Read queries of the import engine (tenant scoped by the models): the targets of an import, the history of batches and their lines.
 */
final class ImportQueries
{
    public function account(string $id): BankAccount
    {
        return BankAccount::query()->findOrFail($id);
    }

    public function profile(?string $id): ?BankImportProfile
    {
        return $id === null ? null : BankImportProfile::query()->findOrFail($id);
    }

    public function line(string $id): ImportedStatementLine
    {
        return ImportedStatementLine::query()->findOrFail($id);
    }

    public function batch(string $id): BankStatementImportBatch
    {
        return BankStatementImportBatch::query()->with(['bankAccount', 'profile'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $filters  `bank_account_id`, `status`, `file_format`, `from`, `to` (dates of the import).
     * @return LengthAwarePaginator<int, BankStatementImportBatch>
     */
    public function batches(array $filters, int $perPage): LengthAwarePaginator
    {
        return BankStatementImportBatch::query()
            ->with(['bankAccount', 'profile'])
            ->when($filters['bank_account_id'] ?? null, fn ($q, $v) => $q->where('bank_account_id', $v))
            ->when($filters['status'] ?? null, fn ($q, $v) => $q->where('status', $v))
            ->when($filters['file_format'] ?? null, fn ($q, $v) => $q->where('file_format', $v))
            ->when($filters['from'] ?? null, fn ($q, $v) => $q->whereDate('imported_at', '>=', $v))
            ->when($filters['to'] ?? null, fn ($q, $v) => $q->whereDate('imported_at', '<=', $v))
            ->orderByDesc('imported_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  `reconciliation_status`, `posting_mode`.
     * @return LengthAwarePaginator<int, ImportedStatementLine>
     */
    public function batchLines(string $batchId, array $filters, int $perPage): LengthAwarePaginator
    {
        return ImportedStatementLine::query()
            ->where('batch_id', $batchId)
            ->when($filters['reconciliation_status'] ?? null, fn ($q, $v) => $q->where('reconciliation_status', $v))
            ->when($filters['posting_mode'] ?? null, fn ($q, $v) => $q->where('posting_mode', $v))
            ->orderBy('line_number')
            ->paginate($perPage);
    }
}
