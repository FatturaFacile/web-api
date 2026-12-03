<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Modules\Quality\Models\QmsNonconformity;

/**
 * An 8D problem solving report: eight disciplines stored as JSON per discipline, linked to one or more non-conformities or standalone (audit, compliance, other).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $number
 * @property string $title
 * @property string $origin
 * @property string $kind
 * @property int $current_discipline
 * @property string $status
 * @property string|null $leader_id
 * @property Carbon|null $target_date
 * @property array<string, mixed>|null $d1_team
 * @property array<string, mixed>|null $d2_problem
 * @property array<string, mixed>|null $d3_containment
 * @property array<string, mixed>|null $d4_root_cause
 * @property string|null $d5_notes
 * @property string|null $d6_notes
 * @property array<string, mixed>|null $d7_prevention
 * @property array<string, mixed>|null $d8_closure
 * @property Carbon|null $effectiveness_verified_at
 * @property string|null $effectiveness_result
 * @property string|null $effectiveness_notes
 * @property string|null $opened_by
 * @property Carbon|null $closed_at
 * @property Carbon|null $cancelled_at
 * @property string|null $cancel_reason
 * @property Collection<int, QmsNonconformity> $ncrs Set by the service (relation not defined on the model).
 */
final class EightDReport extends BaseEnterpriseModel
{
    public const array Origins = ['ncr', 'audit', 'compliance', 'other'];

    public const array Kinds = ['corrective', 'preventive', 'both'];

    public const array Statuses = ['open', 'in_progress', 'completed', 'verified', 'cancelled'];

    public const array ActiveStatuses = ['open', 'in_progress'];

    public const array Disciplines = [1, 2, 3, 4, 5, 6, 7, 8];

    protected $table = 'qmc_eight_d_reports';

    protected function casts(): array
    {
        return [
            'current_discipline' => 'integer',
            'target_date' => 'date',
            'd1_team' => 'array',
            'd2_problem' => 'array',
            'd3_containment' => 'array',
            'd4_root_cause' => 'array',
            'd7_prevention' => 'array',
            'd8_closure' => 'array',
            'effectiveness_verified_at' => 'datetime',
            'closed_at' => 'datetime',
            'cancelled_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<EightDAction, $this>
     */
    public function actions(): HasMany
    {
        return $this->hasMany(EightDAction::class, 'eight_d_id')->orderBy('discipline')->orderBy('created_at');
    }

    /**
     * @return HasMany<EightDNcrLink, $this>
     */
    public function ncrLinks(): HasMany
    {
        return $this->hasMany(EightDNcrLink::class, 'eight_d_id');
    }
}
