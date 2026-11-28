<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\AiType;
use Modules\EquineVertical\Domain\Enums\BreedingContractType;
use Modules\EquineVertical\Domain\Enums\LfgStatus;

/**
 * Breeding cycle of a mare: contract, live foal guarantee (48 hours), insemination and pregnancy checks.
 *
 * @property string $mare_dossier_id
 * @property string|null $stallion_dossier_id
 * @property string|null $stallion_name
 * @property string|null $stallion_ueln
 * @property BreedingContractType $contract_type
 * @property int $season_year
 * @property string $contract_fee_net
 * @property string $vat_rate
 * @property LfgStatus $lfg_status
 * @property Carbon|null $lfg_deadline_at
 * @property Carbon|null $insemination_at
 * @property AiType|null $ai_type
 * @property list<array<string, mixed>>|null $pregnancy_checks
 * @property Carbon|null $foaled_at
 * @property bool|null $live_foal
 * @property bool|null $alive_at_48h
 */
final class ReproductionCycle extends BaseEnterpriseModel
{
    protected $table = 'equine_mare_reproduction_cycles';

    protected function casts(): array
    {
        return [
            'contract_type' => BreedingContractType::class,
            'season_year' => 'integer',
            'contract_fee_net' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'lfg_status' => LfgStatus::class,
            'lfg_deadline_at' => 'datetime',
            'insemination_at' => 'datetime',
            'ai_type' => AiType::class,
            'pregnancy_checks' => 'array',
            'foaled_at' => 'datetime',
            'live_foal' => 'boolean',
            'alive_at_48h' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function mare(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'mare_dossier_id');
    }

    /**
     * @return HasMany<FollicularExam, $this>
     */
    public function exams(): HasMany
    {
        return $this->hasMany(FollicularExam::class, 'cycle_id');
    }
}
