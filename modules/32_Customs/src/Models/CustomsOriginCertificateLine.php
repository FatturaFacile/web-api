<?php

declare(strict_types=1);

namespace Modules\Customs\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One goods line of an origin certificate.
 *
 * @property string $id
 * @property string $certificate_id
 * @property int $line_number
 * @property string|null $invoice_item_id
 * @property string $description
 * @property string $hs_code
 * @property string $origin_criterion
 * @property string|null $origin_criterion_detail
 * @property string|null $country_of_origin
 * @property string $quantity
 * @property string|null $unit
 * @property string|null $gross_weight_kg
 * @property string $value
 */
final class CustomsOriginCertificateLine extends CustomsRecord
{
    protected $table = 'customs_origin_certificate_lines';

    protected function casts(): array
    {
        return [
            'line_number' => 'integer',
            'quantity' => 'decimal:4',
            'gross_weight_kg' => 'decimal:3',
            'value' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<CustomsOriginCertificate, $this>
     */
    public function certificate(): BelongsTo
    {
        return $this->belongsTo(CustomsOriginCertificate::class, 'certificate_id');
    }
}
