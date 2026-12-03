<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletes;

final class VidaDrrSubmission extends Model
{
    use BelongsToTenant;
    use HasUuids;
    use SoftDeletes;

    protected $table = 'vida_drr_submissions';

    protected $fillable = [
        'tenant_id',
        'invoice_id',
        'invoice_number',
        'supply_date',
        'seller_country',
        'buyer_country',
        'buyer_vat_number',
        'regime',
        'taxable_amount',
        'tax_amount',
        'currency_code',
        'uncl5305_category_code',
        'status',
        'drr_payload',
        'en16931_xml_hash',
        'submitted_at',
        'acknowledged_at',
        'error_message',
    ];

    protected function casts(): array
    {
        return [
            'supply_date' => 'date',
            'taxable_amount' => 'decimal:2',
            'tax_amount' => 'decimal:2',
            'drr_payload' => 'array',
            'submitted_at' => 'datetime',
            'acknowledged_at' => 'datetime',
        ];
    }
}
