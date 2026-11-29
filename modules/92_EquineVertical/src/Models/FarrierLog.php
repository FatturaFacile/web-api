<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\FarrierServiceType;

/**
 * Farrier session: trimming, shoeing or orthopedic shoeing, with the next cycle date.
 *
 * @property string $dossier_id
 * @property Carbon $performed_on
 * @property FarrierServiceType $service_type
 * @property int $interval_weeks
 * @property Carbon $next_due_date
 * @property string|null $farrier_name
 * @property string|null $notes
 * @property string $fee_net
 * @property string $vat_rate
 */
final class FarrierLog extends BaseEnterpriseModel
{
    protected $table = 'equine_farrier_shoeing_logs';

    protected function casts(): array
    {
        return [
            'performed_on' => 'date:Y-m-d',
            'service_type' => FarrierServiceType::class,
            'interval_weeks' => 'integer',
            'next_due_date' => 'date:Y-m-d',
            'fee_net' => 'decimal:2',
            'vat_rate' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'dossier_id');
    }
}
