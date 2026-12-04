<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class ScrapPurchaseReceipt extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'scrap_purchase_receipts';

    protected $fillable = [
        'tenant_id',
        'receipt_number',
        'weighbridge_ticket_id',
        'seller_full_name',
        'seller_tax_code',
        'id_document_type',
        'id_document_number',
        'id_issuing_authority',
        'id_document_photo_path',
        'id_verified',
        'id_verified_at',
        'waste_origin_declaration',
        'payment_method',
        'currency',
        'total_amount',
        'aml_compliant',
    ];

    protected $casts = [
        'id_verified' => 'boolean',
        'id_verified_at' => 'datetime',
        'total_amount' => 'float',
        'aml_compliant' => 'boolean',
    ];

    public function ticket(): BelongsTo
    {
        return $this->belongsTo(WeighbridgeTicket::class, 'weighbridge_ticket_id');
    }
}
