<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\UniversalBankStatementImporter\Domain\Enums\LineReconciliationStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;

/**
 * A normalized movement of an imported statement, ready for the reconciliation engine (Mod 012) or for a direct ledger posting.
 *
 * @property string $batch_id
 * @property string $bank_account_id
 * @property int $line_number
 * @property CarbonInterface $booking_date
 * @property CarbonInterface|null $value_date
 * @property string $amount
 * @property string $currency
 * @property string|null $original_amount
 * @property string|null $original_currency
 * @property string|null $exchange_rate
 * @property string|null $fee_amount
 * @property string|null $description
 * @property array<string, mixed>|null $structured_remittance
 * @property string|null $external_tx_ref
 * @property string|null $counterparty_name
 * @property string|null $counterparty_iban
 * @property string $deduplication_hash
 * @property string|null $matched_rule_id
 * @property string|null $extracted_invoice_ref
 * @property string|null $extracted_qr_scor_ref
 * @property string|null $extracted_customer_code
 * @property PostingMode $posting_mode
 * @property string|null $target_gl_account_id
 * @property LineReconciliationStatus $reconciliation_status
 * @property string|null $reconciliation_ref_id
 * @property string|null $posting_error
 * @property array<string, mixed>|null $raw_payload
 */
final class ImportedStatementLine extends BaseEnterpriseModel
{
    protected $table = 'imported_statement_lines';

    protected function casts(): array
    {
        return [
            'line_number' => 'integer',
            'booking_date' => 'date',
            'value_date' => 'date',
            'amount' => 'decimal:4',
            'original_amount' => 'decimal:4',
            'exchange_rate' => 'decimal:8',
            'fee_amount' => 'decimal:4',
            'structured_remittance' => 'array',
            'posting_mode' => PostingMode::class,
            'reconciliation_status' => LineReconciliationStatus::class,
            'raw_payload' => 'array',
        ];
    }

    /** @return BelongsTo<BankStatementImportBatch, $this> */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(BankStatementImportBatch::class, 'batch_id');
    }

    /** @return BelongsTo<BankRegexRule, $this> */
    public function matchedRule(): BelongsTo
    {
        return $this->belongsTo(BankRegexRule::class, 'matched_rule_id');
    }
}
