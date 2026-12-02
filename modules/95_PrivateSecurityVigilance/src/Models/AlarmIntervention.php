<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmOutcome;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmType;

/**
 * Digital alarm intervention report.
 *
 * @property string $report_number
 * @property string $customer_id
 * @property string|null $site_id
 * @property string|null $vigilance_contract_id
 * @property string|null $guard_shift_schedule_id
 * @property string|null $assigned_guard_id
 * @property string|null $dispatched_by_operator_id
 * @property string|null $alarm_zone
 * @property AlarmType $alarm_type
 * @property Carbon $alarm_received_at
 * @property Carbon|null $guard_dispatched_at
 * @property Carbon|null $guard_arrived_at
 * @property Carbon|null $intervention_closed_at
 * @property int|null $dispatch_reaction_seconds
 * @property int|null $travel_seconds
 * @property float|null $total_response_minutes
 * @property int|null $sla_target_minutes
 * @property bool|null $sla_met
 * @property AlarmOutcome|null $outcome
 * @property bool $police_notified
 * @property string|null $police_case_number
 * @property string|null $findings_summary
 * @property array<int, array<string, mixed>>|null $photo_attachments
 * @property string|null $customer_signature_data
 * @property string|null $customer_signer_name
 * @property Carbon|null $signed_at
 * @property bool $billable_extra_callout
 * @property string|null $billed_invoice_id
 * @property Site|null $site
 * @property SecurityGuard|null $securityGuard
 * @property VigilanceContract|null $contract
 */
final class AlarmIntervention extends BaseEnterpriseModel
{
    protected $table = 'psv_alarm_interventions';

    protected function casts(): array
    {
        return [
            'alarm_type' => AlarmType::class,
            'outcome' => AlarmOutcome::class,
            'alarm_received_at' => 'datetime',
            'guard_dispatched_at' => 'datetime',
            'guard_arrived_at' => 'datetime',
            'intervention_closed_at' => 'datetime',
            'signed_at' => 'datetime',
            'total_response_minutes' => 'float',
            'sla_met' => 'boolean',
            'police_notified' => 'boolean',
            'billable_extra_callout' => 'boolean',
            'photo_attachments' => 'array',
        ];
    }

    /**
     * @return BelongsTo<Site, $this>
     */
    public function site(): BelongsTo
    {
        return $this->belongsTo(Site::class, 'site_id');
    }

    /**
     * @return BelongsTo<VigilanceContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(VigilanceContract::class, 'vigilance_contract_id');
    }

    /**
     * @return BelongsTo<SecurityGuard, $this>
     */
    public function securityGuard(): BelongsTo
    {
        return $this->belongsTo(SecurityGuard::class, 'assigned_guard_id');
    }

    /**
     * @return BelongsTo<GuardShiftSchedule, $this>
     */
    public function shift(): BelongsTo
    {
        return $this->belongsTo(GuardShiftSchedule::class, 'guard_shift_schedule_id');
    }
}
