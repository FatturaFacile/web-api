<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\AdministrationRoute;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Enums\RevChannel;
use Modules\EquineVertical\Domain\Enums\RevStatus;

/**
 * Administration of a medication with the DPA outcome, the FEI antidoping clearance and the REV / OMedV record.
 *
 * @property string $dossier_id
 * @property string|null $visit_id
 * @property string $lot_id
 * @property string $substance_code
 * @property AdministrationRoute $route
 * @property string $dose_ml
 * @property string $lot_code
 * @property Carbon $administered_at
 * @property string|null $prescription_note
 * @property int $detection_time_hours
 * @property int $withdrawal_time_hours
 * @property Carbon|null $fei_antidoping_clearance_at
 * @property FoodChainStatus $food_chain_status
 * @property Carbon|null $meat_withdrawal_until
 * @property bool $passport_endorsed
 * @property RevChannel $rev_channel
 * @property RevStatus $rev_status
 * @property string|null $rev_protocol_number
 * @property array<string, mixed>|null $rev_payload
 * @property string|null $administered_by
 */
final class MedicationAdministration extends BaseEnterpriseModel
{
    protected $table = 'equine_medication_administrations';

    protected function casts(): array
    {
        return [
            'route' => AdministrationRoute::class,
            'dose_ml' => 'decimal:3',
            'administered_at' => 'datetime',
            'detection_time_hours' => 'integer',
            'withdrawal_time_hours' => 'integer',
            'fei_antidoping_clearance_at' => 'datetime',
            'food_chain_status' => FoodChainStatus::class,
            'meat_withdrawal_until' => 'date:Y-m-d',
            'passport_endorsed' => 'boolean',
            'rev_channel' => RevChannel::class,
            'rev_status' => RevStatus::class,
            'rev_payload' => 'array',
        ];
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'dossier_id');
    }

    /**
     * @return BelongsTo<MedicationLot, $this>
     */
    public function lot(): BelongsTo
    {
        return $this->belongsTo(MedicationLot::class, 'lot_id');
    }
}
