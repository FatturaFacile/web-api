<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Enums\BatchStatus;
use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\Treasury\Models\BankAccount;

/**
 * Collection remittance (distinta di incasso e smobilizzo).
 *
 * @property string $company_bank_account_id
 * @property string|null $bank_credit_line_id
 * @property int $batch_number
 * @property CarbonInterface $remittance_date
 * @property CarbonInterface $execution_date
 * @property BatchType $batch_type
 * @property AccountingMode $accounting_mode
 * @property BatchStatus $status
 * @property string $currency
 * @property string $total_amount
 * @property string $advance_percentage
 * @property string $advance_amount
 * @property string $credit_line_limit_used
 * @property string $accrued_interest_estimate
 * @property string $commission_amount
 * @property int $grace_days
 * @property string|null $creditor_identifier
 * @property string|null $sia_code
 * @property string|null $factor_name
 * @property string|null $factor_iban
 * @property string|null $pain008_version
 * @property string|null $generated_file_path
 * @property string|null $generated_file_name
 * @property string|null $generated_file_sha256
 * @property string|null $assifact_xml_file_path
 * @property string|null $fatturapa_cession_xml_path
 * @property string|null $cession_bordereau_path
 * @property string|null $presentation_journal_entry_id
 */
final class CollectionRemittanceBatch extends BaseEnterpriseModel
{
    protected $table = 'collection_remittance_batches';

    protected function casts(): array
    {
        return [
            'remittance_date' => 'date',
            'execution_date' => 'date',
            'batch_type' => BatchType::class,
            'accounting_mode' => AccountingMode::class,
            'status' => BatchStatus::class,
            'batch_number' => 'integer',
            'grace_days' => 'integer',
            'total_amount' => 'decimal:2',
            'advance_percentage' => 'decimal:2',
            'advance_amount' => 'decimal:2',
            'credit_line_limit_used' => 'decimal:2',
            'accrued_interest_estimate' => 'decimal:2',
            'commission_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'company_bank_account_id');
    }

    /** @return BelongsTo<BankCreditLine, $this> */
    public function creditLine(): BelongsTo
    {
        return $this->belongsTo(BankCreditLine::class, 'bank_credit_line_id');
    }

    /** @return HasMany<CollectionRemittanceItem, $this> */
    public function items(): HasMany
    {
        return $this->hasMany(CollectionRemittanceItem::class, 'batch_id');
    }

    /** @return HasMany<UnpaidReturnAndRecall, $this> */
    public function unpaids(): HasMany
    {
        return $this->hasMany(UnpaidReturnAndRecall::class, 'remittance_batch_id');
    }
}
