<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * SDI notification (NS, RC, MC, NE, DT, AT, MT) of a sent or received invoice.
 *
 * @property string|null $aruba_transmission_id
 * @property string $direction
 * @property string $notify_type
 * @property string $filename
 * @property string|null $invoice_filename
 * @property string|null $sdi_id
 * @property string|null $result
 * @property string|null $outcome_code
 * @property CarbonInterface|null $notified_at
 * @property string|null $xml_content
 * @property array<string, mixed>|null $payload
 */
final class ArubaNotification extends BaseEnterpriseModel
{
    protected $table = 'aruba_notifications';

    protected function casts(): array
    {
        return ['notified_at' => 'datetime', 'payload' => 'array'];
    }

    /** @return BelongsTo<ArubaTransmission, $this> */
    public function transmission(): BelongsTo
    {
        return $this->belongsTo(ArubaTransmission::class, 'aruba_transmission_id');
    }
}
