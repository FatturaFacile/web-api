<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;

class WeighbridgeTicket extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'weighbridge_tickets';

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
        'first_weigh_at',
        'second_weigh_at',
        'notes',
    ];

    protected $casts = [
        'is_private_seller' => 'boolean',
        'gross_kg' => 'float',
        'tare_kg' => 'float',
        'net_kg' => 'float',
        'payable_net_kg' => 'float',
        'total_amount' => 'float',
        'first_weigh_at' => 'datetime',
        'second_weigh_at' => 'datetime',
    ];

    public function items(): HasMany
    {
        return $this->hasMany(WeighbridgeTicketItem::class, 'weighbridge_ticket_id');
    }

    public function photos(): HasMany
    {
        return $this->hasMany(WeighbridgeTicketPhoto::class, 'weighbridge_ticket_id');
    }

    public function purchaseReceipt(): HasOne
    {
        return $this->hasOne(ScrapPurchaseReceipt::class, 'weighbridge_ticket_id');
    }
}
