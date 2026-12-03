<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\Invoicing\Models\InvoiceInstallment;

/**
 * One receivable (invoice installment) inside a remittance batch.
 *
 * @property string $batch_id
 * @property string $installment_id
 * @property string $customer_id
 * @property string|null $mandate_id
 * @property string $amount
 * @property string $advance_amount
 * @property string $fee_amount
 * @property CarbonInterface|null $refund_window_ends_at
 * @property CarbonInterface $due_date
 * @property string|null $mandate_reference
 * @property MandateSequenceType|null $sequence_type
 * @property string|null $debtor_iban
 * @property string|null $debtor_abi
 * @property string|null $debtor_cab
 * @property string|null $qrr_reference
 * @property string $end_to_end_id
 * @property ItemStatus $status
 * @property string|null $settlement_journal_entry_id
 * @property CarbonInterface|null $settled_at
 */
final class CollectionRemittanceItem extends BaseEnterpriseModel
{
    protected $table = 'collection_remittance_items';

    protected function casts(): array
    {
        return [
            'amount' => 'decimal:2',
            'advance_amount' => 'decimal:2',
            'fee_amount' => 'decimal:2',
            'refund_window_ends_at' => 'date',
            'due_date' => 'date',
            'sequence_type' => MandateSequenceType::class,
            'status' => ItemStatus::class,
            'settled_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<CollectionRemittanceBatch, $this> */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(CollectionRemittanceBatch::class, 'batch_id');
    }

    /** @return BelongsTo<InvoiceInstallment, $this> */
    public function installment(): BelongsTo
    {
        return $this->belongsTo(InvoiceInstallment::class, 'installment_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /** @return BelongsTo<DirectDebitMandate, $this> */
    public function mandate(): BelongsTo
    {
        return $this->belongsTo(DirectDebitMandate::class, 'mandate_id');
    }
}
