<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Stock held for a channel (till, web shop) so the other channels cannot sell it.
 */
final class RetailStockReservation extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'retail_stock_reservations';

    protected $fillable = ['tenant_id', 'product_id', 'warehouse_id', 'channel', 'quantity', 'status', 'reference', 'expires_at'];

    protected function casts(): array
    {
        return ['quantity' => 'decimal:4', 'expires_at' => 'datetime'];
    }

    public const array Statuses = ['active', 'committed', 'released', 'expired'];
}
