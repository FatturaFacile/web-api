<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;

/**
 * An event of the sales channels (sale, session closure, stock change, order) read by the web shops and the tills.
 */
final class RetailChannelEvent extends Model
{
    use BelongsToTenant;

    protected $table = 'retail_channel_events';

    protected $fillable = ['tenant_id', 'type', 'channel', 'payload', 'occurred_at'];

    protected function casts(): array
    {
        return ['payload' => 'array', 'occurred_at' => 'datetime'];
    }

    public const array Types = ['pos_sale_completed', 'session_closed', 'stock_updated', 'order_placed'];
}
