<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\MultiplierMode;
use Modules\SoftwareMspOperations\Domain\Enums\RolloverPolicy;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;

/**
 * Prepaid-hours (Monte Ore) service contract of a customer: hour pack, rounding / grace / multiplier rules, SLA matrix, low-balance threshold and renewal settings.
 *
 * @property ContractStatus $status
 * @property Carbon $starts_on
 * @property Carbon|null $ends_on
 * @property string $purchased_hours
 * @property string $rollover_hours
 * @property string $consumed_hours
 * @property string $min_hours_threshold
 * @property int $increment_minutes
 * @property int $grace_minutes
 * @property MultiplierMode $multiplier_mode
 * @property array<string, mixed>|null $band_multipliers
 * @property array<string, mixed>|null $priority_multipliers
 * @property array<string, mixed>|null $business_hours
 * @property RolloverPolicy $rollover_policy
 * @property string|null $rollover_cap_hours
 * @property bool $auto_renewal_proposal
 * @property string $renewal_pack_hours
 * @property string $renewal_hourly_rate
 * @property string $renewal_tax_rate
 * @property string $monthly_fee
 * @property string $hourly_rate
 * @property array<string, mixed>|null $financial_links
 * @property Carbon|null $low_balance_notified_at
 */
final class MspContract extends BaseEnterpriseModel
{
    protected $table = 'msp_contracts';

    protected function casts(): array
    {
        return [
            'status' => ContractStatus::class,
            'starts_on' => 'date',
            'ends_on' => 'date',
            'purchased_hours' => 'decimal:4',
            'rollover_hours' => 'decimal:4',
            'consumed_hours' => 'decimal:4',
            'min_hours_threshold' => 'decimal:2',
            'increment_minutes' => 'integer',
            'grace_minutes' => 'integer',
            'multiplier_mode' => MultiplierMode::class,
            'band_multipliers' => 'array',
            'priority_multipliers' => 'array',
            'business_hours' => 'array',
            'rollover_policy' => RolloverPolicy::class,
            'rollover_cap_hours' => 'decimal:2',
            'auto_renewal_proposal' => 'boolean',
            'renewal_pack_hours' => 'decimal:2',
            'renewal_hourly_rate' => 'decimal:2',
            'renewal_tax_rate' => 'decimal:2',
            'monthly_fee' => 'decimal:2',
            'hourly_rate' => 'decimal:2',
            'financial_links' => 'array',
            'low_balance_notified_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return BelongsTo<SlaPolicyMatrix, $this>
     */
    public function slaMatrix(): BelongsTo
    {
        return $this->belongsTo(SlaPolicyMatrix::class, 'sla_policy_matrix_id');
    }

    /**
     * @return HasMany<TicketTimeDeduction, $this>
     */
    public function deductions(): HasMany
    {
        return $this->hasMany(TicketTimeDeduction::class, 'msp_contract_id');
    }

    /**
     * @return HasMany<MspRenewalProposal, $this>
     */
    public function proposals(): HasMany
    {
        return $this->hasMany(MspRenewalProposal::class, 'msp_contract_id');
    }

    /**
     * Hours still available: purchased plus rolled over, minus consumed.
     */
    public function balanceHours(): string
    {
        return Decimal::sub(Decimal::add((string) ($this->attributes['purchased_hours'] ?? '0'), (string) ($this->attributes['rollover_hours'] ?? '0'), 4), (string) ($this->attributes['consumed_hours'] ?? '0'), 4);
    }

    public function totalHours(): string
    {
        return Decimal::add((string) ($this->attributes['purchased_hours'] ?? '0'), (string) ($this->attributes['rollover_hours'] ?? '0'), 4);
    }
}
