<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One debit of a collection batch: an open customer receivable collected under a mandate.
 *
 * @property string $sdd_collection_batch_id
 * @property string $mandate_id
 * @property string $receivable_item_id
 * @property string|null $prenotification_id
 * @property string $amount
 * @property string $sequence_type
 * @property string $end_to_end_id
 * @property string|null $remittance_info
 * @property string $status
 * @property string|null $return_reason_code
 * @property CarbonInterface|null $returned_at
 */
final class SddCollectionItem extends BaseEnterpriseModel
{
    public const string PENDING = 'pending';

    public const string RETURNED = 'returned';

    public const string COLLECTED = 'collected';

    protected $table = 'sdd_collection_items';

    protected function casts(): array
    {
        return ['amount' => 'decimal:2', 'returned_at' => 'datetime'];
    }

    /**
     * @return BelongsTo<SddCollectionBatch, $this>
     */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(SddCollectionBatch::class, 'sdd_collection_batch_id');
    }

    /**
     * @return BelongsTo<SddMandate, $this>
     */
    public function mandate(): BelongsTo
    {
        return $this->belongsTo(SddMandate::class, 'mandate_id');
    }
}
