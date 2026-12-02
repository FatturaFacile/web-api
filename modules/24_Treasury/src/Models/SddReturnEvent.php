<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A rejected, returned or refunded direct debit (R-transaction) and what was done about it.
 *
 * @property string $sdd_collection_item_id
 * @property string $mandate_id
 * @property string $receivable_item_id
 * @property string $reason_code
 * @property string|null $reason_description
 * @property string $amount
 * @property string $bank_fee
 * @property string|null $source_file
 * @property string|null $mandate_action
 * @property string|null $reversal_journal_id
 * @property CarbonInterface $processed_at
 */
final class SddReturnEvent extends BaseEnterpriseModel
{
    protected $table = 'sdd_return_events';

    protected function casts(): array
    {
        return ['amount' => 'decimal:2', 'bank_fee' => 'decimal:2', 'processed_at' => 'datetime'];
    }
}
