<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * An 8D / CAPA investigation linked to one or more NCRs: team (D1), problem description 5W2H (D2), root cause with 5 whys and
 * Ishikawa 6M (D4), implementation and validation (D6), systemic prevention (D7) and effectiveness verification with sign-off (D8).
 * The tasks of D3 (containment), D5 (corrective) and D7 (preventive) are QiEightDAction rows.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $number
 * @property string $title
 * @property string $status
 * @property string $current_discipline
 * @property string|null $lead_owner_id
 * @property list<string>|null $team_member_ids
 * @property array<string, mixed>|null $problem_description
 * @property list<array{why: string, answer: string}>|null $five_whys
 * @property array<string, list<string>>|null $ishikawa
 * @property string|null $root_cause_summary
 * @property string|null $implementation_notes
 * @property string|null $validation_notes
 * @property string|null $systemic_notes
 * @property Carbon|null $effectiveness_check_date
 * @property string $verification_outcome
 * @property string|null $verification_notes
 * @property string|null $signed_off_by
 * @property Carbon|null $signed_off_at
 * @property Carbon|null $closed_at
 */
final class QiEightD extends BaseEnterpriseModel
{
    protected $table = 'qi_eight_d_investigations';

    protected function casts(): array
    {
        return [
            'team_member_ids' => 'array',
            'problem_description' => 'array',
            'five_whys' => 'array',
            'ishikawa' => 'array',
            'effectiveness_check_date' => 'date',
            'signed_off_at' => 'datetime',
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsToMany<QiNcr, $this, QiEightDNcrLink, 'pivot'>
     */
    public function ncrs(): BelongsToMany
    {
        return $this->belongsToMany(QiNcr::class, 'qi_eight_d_ncr', 'eight_d_id', 'ncr_id')->using(QiEightDNcrLink::class)->withTimestamps();
    }

    /**
     * @return HasMany<QiEightDAction, $this>
     */
    public function actions(): HasMany
    {
        return $this->hasMany(QiEightDAction::class, 'eight_d_id')->orderBy('due_date');
    }
}
