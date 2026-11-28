<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\BagItemStatus;

/**
 * One frame of a sample bag, tracked by tray and barcode.
 *
 * @property string $bag_id
 * @property string $variant_id
 * @property int $tray_number
 * @property string $barcode
 * @property BagItemStatus $status
 * @property string $unit_price
 * @property Carbon|null $resolved_at
 */
final class SampleBagItem extends BaseEnterpriseModel
{
    protected $table = 'eyewear_agent_sample_bag_items';

    protected function casts(): array
    {
        return [
            'tray_number' => 'integer',
            'status' => BagItemStatus::class,
            'unit_price' => 'decimal:2',
            'resolved_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<SampleBag, $this>
     */
    public function bag(): BelongsTo
    {
        return $this->belongsTo(SampleBag::class, 'bag_id');
    }

    /**
     * @return BelongsTo<Variant, $this>
     */
    public function variant(): BelongsTo
    {
        return $this->belongsTo(Variant::class, 'variant_id');
    }
}
