<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;

/**
 * @property string $id
 * @property string $tenant_id
 * @property string $ticket_number
 * @property string $direction
 * @property string $status
 * @property string $license_plate
 * @property string|null $driver_name
 * @property string|null $supplier_id
 * @property string|null $supplier_name
 * @property bool $is_private_seller
 * @property float $gross_kg
 * @property float $tare_kg
 * @property float $net_kg
 * @property float $payable_net_kg
 * @property string $weigh_mode
 * @property string|null $scale_id
 * @property string $currency
 * @property float $total_amount
 * @property string|null $invoice_id
 * @property Carbon|null $first_weighed_at
 * @property Carbon|null $second_weighed_at
 * @property string|null $notes
 * @property Collection<int, WeighbridgeTicketItem> $items
 */
class WeighbridgeTicket extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'weighbridge_tickets';

    protected $attributes = [
        'direction' => 'INBOUND',
        'status' => 'FIRST_WEIGH',
        'tare_kg' => 0,
        'net_kg' => 0,
    ];

    protected $fillable = [
        'tenant_id',
        'ticket_number',
        'direction',
        'status',
        'license_plate',
        'driver_name',
        'supplier_id',
        'supplier_name',
        'is_private_seller',
        'gross_kg',
        'tare_kg',
        'net_kg',
        'payable_net_kg',
        'weigh_mode',
        'scale_id',
        'currency',
        'total_amount',
        'invoice_id',
        'first_weighed_at',
        'second_weighed_at',
        'notes',
    ];

    protected $casts = [
        'is_private_seller' => 'boolean',
        'gross_kg' => 'float',
        'tare_kg' => 'float',
        'net_kg' => 'float',
        'payable_net_kg' => 'float',
        'total_amount' => 'float',
        'first_weighed_at' => 'datetime',
        'second_weighed_at' => 'datetime',
    ];

    /**
     * The table is shared with Inventory: scrap intake tickets are the ones identified by a license plate.
     */
    protected static function booted(): void
    {
        static::addGlobalScope('scrap_metal', static fn (Builder $query) => $query->whereNotNull($query->qualifyColumn('license_plate')));
    }

    /**
     * @return HasMany<WeighbridgeTicketItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(WeighbridgeTicketItem::class, 'weighbridge_ticket_id');
    }

    /**
     * @return HasMany<WeighbridgeTicketPhoto, $this>
     */
    public function photos(): HasMany
    {
        return $this->hasMany(WeighbridgeTicketPhoto::class, 'weighbridge_ticket_id');
    }

    /**
     * @return HasOne<ScrapPurchaseReceipt, $this>
     */
    public function purchaseReceipt(): HasOne
    {
        return $this->hasOne(ScrapPurchaseReceipt::class, 'weighbridge_ticket_id');
    }
}
