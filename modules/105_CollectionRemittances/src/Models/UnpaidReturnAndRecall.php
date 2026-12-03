<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;

/**
 * An unpaid Ri.Ba., SEPA R-transaction or LSV+ rejection with its consequences: the reopened receivable, the penalty debit note, the journal entry.
 *
 * @property string $remittance_batch_id
 * @property string $remittance_item_id
 * @property string $original_installment_id
 * @property string $customer_id
 * @property ReturnType $return_type
 * @property RTransaction|null $r_transaction
 * @property string $return_reason_code_iso
 * @property string $return_reason_source
 * @property CarbonInterface $return_date
 * @property string $original_amount
 * @property string $bank_unpaid_charges_amount
 * @property string $customer_penalty_rebill_amount
 * @property string|null $reopened_installment_id
 * @property string|null $penalty_debit_note_id
 * @property string|null $journal_entry_id
 * @property string $input_channel
 */
final class UnpaidReturnAndRecall extends BaseEnterpriseModel
{
    protected $table = 'collection_unpaid_returns';

    protected function casts(): array
    {
        return [
            'return_type' => ReturnType::class,
            'r_transaction' => RTransaction::class,
            'return_date' => 'date',
            'original_amount' => 'decimal:2',
            'bank_unpaid_charges_amount' => 'decimal:2',
            'customer_penalty_rebill_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<CollectionRemittanceBatch, $this> */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(CollectionRemittanceBatch::class, 'remittance_batch_id');
    }

    /** @return BelongsTo<CollectionRemittanceItem, $this> */
    public function item(): BelongsTo
    {
        return $this->belongsTo(CollectionRemittanceItem::class, 'remittance_item_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return BelongsTo<ReopenedInstallment, $this> */
    public function reopenedInstallment(): BelongsTo
    {
        return $this->belongsTo(ReopenedInstallment::class, 'reopened_installment_id');
    }

    /** @return BelongsTo<PenaltyDebitNote, $this> */
    public function penaltyDebitNote(): BelongsTo
    {
        return $this->belongsTo(PenaltyDebitNote::class, 'penalty_debit_note_id');
    }
}
