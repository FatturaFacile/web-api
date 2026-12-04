<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Invoicing\Models\InvoiceInstallment;

/**
 * The receivable that is open again (status UNPAID_REOPENED) after a returned remittance item. The invoice installments stay fixed at emission
 * (they always sum to the amount due); the reopening is recorded here and appears as an overdue receivable with the new due date.
 *
 * @property string $original_installment_id
 * @property string $invoice_id
 * @property string $customer_id
 * @property CarbonInterface $due_date
 * @property string $amount
 * @property string $status
 */
final class ReopenedInstallment extends BaseEnterpriseModel
{
    public const string STATUS_REOPENED = 'UNPAID_REOPENED';

    protected $table = 'collection_reopened_installments';

    protected function casts(): array
    {
        return ['due_date' => 'date', 'amount' => 'decimal:2'];
    }

    /** @return BelongsTo<InvoiceInstallment, $this> */
    public function originalInstallment(): BelongsTo
    {
        return $this->belongsTo(InvoiceInstallment::class, 'original_installment_id');
    }
}
