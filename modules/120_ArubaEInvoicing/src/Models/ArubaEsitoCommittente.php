<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Buyer outcome (EC01 accepted, EC02 refused) sent to the SDI for a received invoice.
 *
 * @property string|null $aruba_transmission_id
 * @property string $filename
 * @property string $sdi_id
 * @property string $esito
 * @property string|null $numero
 * @property int|null $anno
 * @property int|null $posizione
 * @property string|null $descrizione
 * @property string|null $message_id
 * @property string|null $esito_filename
 * @property string $status
 * @property string|null $error_code
 * @property string|null $error_description
 * @property CarbonInterface|null $submitted_at
 * @property CarbonInterface|null $last_checked_at
 */
final class ArubaEsitoCommittente extends BaseEnterpriseModel
{
    public const string StatusSubmitted = 'submitted';

    public const string StatusProcessing = 'processing';

    public const string StatusOk = 'ok';

    public const string StatusFailed = 'failed';

    protected $table = 'aruba_esiti_committente';

    protected function casts(): array
    {
        return ['submitted_at' => 'datetime', 'last_checked_at' => 'datetime', 'anno' => 'integer', 'posizione' => 'integer'];
    }

    /** @return BelongsTo<ArubaTransmission, $this> */
    public function transmission(): BelongsTo
    {
        return $this->belongsTo(ArubaTransmission::class, 'aruba_transmission_id');
    }
}
