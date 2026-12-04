<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Domain\Enums\BatchStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;

/**
 * Audit trail of one committed statement file.
 *
 * @property string $bank_account_id
 * @property string|null $bank_import_profile_id
 * @property string|null $bank_statement_id
 * @property string $file_name
 * @property string $file_hash_sha256
 * @property FileFormat $file_format
 * @property string|null $statement_number
 * @property CarbonInterface|null $period_from
 * @property CarbonInterface|null $period_to
 * @property string|null $opening_balance
 * @property string|null $closing_balance
 * @property string|null $calculated_closing_balance
 * @property bool|null $balance_verified
 * @property string|null $balance_discrepancy
 * @property string $currency
 * @property int $total_lines
 * @property int $imported_lines_count
 * @property int $duplicate_lines_count
 * @property int $error_lines_count
 * @property BatchStatus $status
 * @property list<string>|null $warnings
 * @property string|null $imported_by
 * @property CarbonInterface|null $imported_at
 */
final class BankStatementImportBatch extends BaseEnterpriseModel
{
    protected $table = 'bank_statement_import_batches';

    protected function casts(): array
    {
        return [
            'file_format' => FileFormat::class,
            'status' => BatchStatus::class,
            'period_from' => 'date',
            'period_to' => 'date',
            'opening_balance' => 'decimal:4',
            'closing_balance' => 'decimal:4',
            'calculated_closing_balance' => 'decimal:4',
            'balance_discrepancy' => 'decimal:4',
            'balance_verified' => 'boolean',
            'warnings' => 'array',
            'imported_at' => 'datetime',
            'total_lines' => 'integer',
            'imported_lines_count' => 'integer',
            'duplicate_lines_count' => 'integer',
            'error_lines_count' => 'integer',
        ];
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'bank_account_id');
    }

    /** @return BelongsTo<BankImportProfile, $this> */
    public function profile(): BelongsTo
    {
        return $this->belongsTo(BankImportProfile::class, 'bank_import_profile_id');
    }

    /** @return HasMany<ImportedStatementLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(ImportedStatementLine::class, 'batch_id');
    }
}
