<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\EyewearManufacturing\Domain\Enums\OrderStatus;

/**
 * B2B order taken at a showroom or trade fair.
 *
 * @property string|null $customer_contact_id
 * @property string $reference
 * @property string|null $campaign
 * @property OrderStatus $status
 * @property int $total_quantity
 * @property string $total_amount
 * @property array<int|string, mixed>|null $pop_assignments
 * @property string|null $created_by
 */
final class TradeOrder extends BaseEnterpriseModel
{
    protected $table = 'eyewear_trade_orders';

    protected function casts(): array
    {
        return [
            'status' => OrderStatus::class,
            'total_quantity' => 'integer',
            'total_amount' => 'decimal:2',
            'pop_assignments' => 'array',
        ];
    }

    /**
     * @return HasMany<TradeOrderLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(TradeOrderLine::class, 'order_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_contact_id');
    }
}
