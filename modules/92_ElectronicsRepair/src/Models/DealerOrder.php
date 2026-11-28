<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\DealerOrderStatus;
use Modules\ElectronicsRepair\Domain\Enums\DealerServiceType;

/**
 * A board repair job sent in by a partner shop, priced from the B2B list of its tier and billed in the monthly cumulative invoice.
 *
 * @property string $dealer_account_id
 * @property string|null $ticket_id
 * @property string $order_number
 * @property DealerServiceType $service_type
 * @property string $device_label
 * @property string|null $serial_or_imei
 * @property string|null $fault_description
 * @property string $list_price
 * @property string $price
 * @property string $currency
 * @property DealerOrderStatus $status
 * @property string|null $billing_month
 * @property Carbon|null $billed_at
 */
final class DealerOrder extends BaseEnterpriseModel
{
    protected $table = 'erepair_b2b_dealer_orders';

    protected function casts(): array
    {
        return [
            'service_type' => DealerServiceType::class,
            'list_price' => 'decimal:2',
            'price' => 'decimal:2',
            'status' => DealerOrderStatus::class,
            'billed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<DealerAccount, $this>
     */
    public function dealer(): BelongsTo
    {
        return $this->belongsTo(DealerAccount::class, 'dealer_account_id');
    }
}
