<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class WeighbridgeTicketPhoto extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'weighbridge_ticket_photos';

    protected $fillable = [
        'tenant_id',
        'weighbridge_ticket_id',
        'camera_id',
        'photo_type',
        'file_path',
        'captured_at',
    ];

    protected $casts = [
        'captured_at' => 'datetime',
    ];

    public function ticket(): BelongsTo
    {
        return $this->belongsTo(WeighbridgeTicket::class, 'weighbridge_ticket_id');
    }
}
