<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ReturnableTransportItems\Domain\Enums\SanitationCycleType;
use Modules\ReturnableTransportItems\Domain\Enums\SanitationStatus;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\Services\ContaminationPolicy;
use Modules\ReturnableTransportItems\Domain\Services\UnitLifecycle;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiSanitationCycle;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

/**
 * Sanitation, allergen compatibility and ADR periodic inspection interlock of the serialized units.
 *
 * - On return a unit that needs cleaning (the type asks for it, or the use counter reached the limit) goes to "returned_pending_sanitation".
 * - A unit that is pending sanitation, in sanitation, quarantined, inspection-expired, in maintenance or retired can never be dispatched; neither can a unit whose
 *   periodic inspection is overdue, whose cleaning is overdue or whose residue is incompatible with the new product. The refusal is a structured violation.
 * - A passed cycle resets the use counter, stamps the cleaning / inspection dates and puts the unit back to "available_clean" when nothing else blocks it.
 */
final class SanitationComplianceService
{
    public function __construct(private readonly UnitLifecycle $lifecycle, private readonly ContaminationPolicy $contamination) {}

    /**
     * @param  list<string>  $allergens  allergens declared by the product that is going to be loaded
     */
    public function assertDispatchable(RtiSerializedUnit $unit, RtiContainerType $type, ?string $hazardClass, array $allergens, bool $foodContact, CarbonInterface $on): void
    {
        $context = ['unit_id' => (string) $unit->getKey(), 'serial_number' => $unit->serial_number, 'status' => $unit->status->value];

        if ($unit->status->blocksDispatch()) {
            throw RtiRuleViolation::because('BLOCKED_'.strtoupper($unit->status->isRetired() ? 'retired' : $unit->status->value), $context + ['reason' => $unit->status->value]);
        }

        if ($type->requires_periodic_inspection && ($unit->next_inspection_due_at === null || $unit->next_inspection_due_at->toDateString() < $on->toDateString())) {
            throw RtiRuleViolation::because('BLOCKED_INSPECTION_EXPIRED', $context + ['reason' => 'inspection_overdue', 'next_inspection_due_at' => $unit->next_inspection_due_at?->toDateString()]);
        }

        if ($unit->next_sanitation_due_at !== null && $unit->next_sanitation_due_at->toDateString() < $on->toDateString()) {
            throw RtiRuleViolation::because('BLOCKED_SANITATION_OVERDUE', $context + ['reason' => 'sanitation_overdue', 'next_sanitation_due_at' => $unit->next_sanitation_due_at->toDateString()]);
        }

        if ($this->useLimitReached($unit, $type)) {
            throw RtiRuleViolation::because('BLOCKED_RETURNED_PENDING_SANITATION', $context + ['reason' => 'use_limit_reached', 'cycles_since_last_sanitation' => $unit->cycles_since_last_sanitation]);
        }

        $code = $this->contamination->incompatibility($unit->last_contained_hazard_class, $unit->allergen_flags ?? [], $hazardClass, $allergens, $foodContact);

        if ($code !== null) {
            throw RtiRuleViolation::because('BLOCKED_INCOMPATIBLE_RESIDUE', $context + ['reason' => $code, 'residue_hazard_class' => $unit->last_contained_hazard_class, 'residue_allergens' => $unit->allergen_flags ?? [], 'new_hazard_class' => $hazardClass]);
        }
    }

    /** The use counter reached the limit of the type (a unit that is cleaned after every use has a limit of 1). */
    public function useLimitReached(RtiSerializedUnit $unit, RtiContainerType $type): bool
    {
        return $type->max_uses_before_sanitation > 0 && $unit->cycles_since_last_sanitation >= $type->max_uses_before_sanitation;
    }

    /** A returned unit has to be cleaned when the type asks for it after every return, or when the use counter reached the limit. */
    public function needsSanitationAfterReturn(RtiSerializedUnit $unit, RtiContainerType $type): bool
    {
        return $type->requires_sanitation_on_return || $this->useLimitReached($unit, $type);
    }

    /**
     * Applies the return of a unit: the use counters and the next status.
     *
     * @param  bool  $quarantine  the operator found the unit damaged or contaminated
     */
    public function applyReturn(RtiSerializedUnit $unit, RtiContainerType $type, CarbonInterface $on, bool $quarantine = false): void
    {
        $unit->total_cycles_count++;
        $unit->cycles_since_last_sanitation++;

        $target = match (true) {
            $quarantine => UnitStatus::QuarantinedIncompatible,
            $this->needsSanitationAfterReturn($unit, $type) => UnitStatus::ReturnedPendingSanitation,
            $this->inspectionOverdue($unit, $type, $on) => UnitStatus::InspectionExpired,
            default => UnitStatus::AvailableClean,
        };

        $this->lifecycle->assertCanTransition($unit->status, $target, $unit->serial_number);
        $unit->status = $target;
    }

    public function inspectionOverdue(RtiSerializedUnit $unit, RtiContainerType $type, CarbonInterface $on): bool
    {
        return $type->requires_periodic_inspection && ($unit->next_inspection_due_at === null || $unit->next_inspection_due_at->toDateString() < $on->toDateString());
    }

    /**
     * Opens a wash or an inspection for a unit that is in the house; a unit that is not yet in sanitation moves there when the cycle starts.
     *
     * @param  array<string, mixed>  $data
     */
    public function open(RtiSerializedUnit $unit, array $data): RtiSanitationCycle
    {
        return DB::transaction(function () use ($unit, $data): RtiSanitationCycle {
            $unit = RtiSerializedUnit::query()->lockForUpdate()->findOrFail($unit->getKey());

            if ($unit->status->isOutside()) {
                throw RtiRuleViolation::because('UNIT_NOT_IN_HOUSE', ['serial_number' => $unit->serial_number, 'status' => $unit->status->value]);
            }

            if (RtiSanitationCycle::query()->where('rti_serialized_unit_id', $unit->getKey())->whereIn('status', [SanitationStatus::Scheduled->value, SanitationStatus::InProgress->value])->exists()) {
                throw RtiRuleViolation::because('CYCLE_ALREADY_OPEN', ['serial_number' => $unit->serial_number]);
            }

            $start = (bool) ($data['start'] ?? true);
            $cycle = RtiSanitationCycle::query()->create([
                'rti_serialized_unit_id' => $unit->getKey(),
                'cycle_type' => $data['cycle_type'],
                'status' => $start ? SanitationStatus::InProgress : SanitationStatus::Scheduled,
                'previous_product_id' => $data['previous_product_id'] ?? $unit->last_contained_product_id,
                'previous_hazard_or_allergen' => $data['previous_hazard_or_allergen'] ?? $this->residueLabel($unit),
                'started_at' => $start ? now() : null,
                'performed_by' => $data['performed_by'] ?? null,
                'notes' => $data['notes'] ?? null,
            ]);

            if ($start) {
                $this->moveTo($unit, UnitStatus::InSanitation);
            }

            return $cycle;
        });
    }

    public function start(RtiSanitationCycle $cycle): RtiSanitationCycle
    {
        return DB::transaction(function () use ($cycle): RtiSanitationCycle {
            $cycle = RtiSanitationCycle::query()->lockForUpdate()->findOrFail($cycle->getKey());

            if ($cycle->status !== SanitationStatus::Scheduled) {
                throw RtiRuleViolation::because('CYCLE_NOT_OPEN', ['status' => $cycle->status->value]);
            }

            $cycle->update(['status' => SanitationStatus::InProgress, 'started_at' => now()]);
            $this->moveTo(RtiSerializedUnit::query()->findOrFail($cycle->rti_serialized_unit_id), UnitStatus::InSanitation);

            return $cycle;
        });
    }

    /**
     * Closes a cycle. Passed: counters and dates are updated, the residue is removed by a decontamination cycle and the unit is released when nothing else blocks
     * it. Failed: the unit is quarantined.
     *
     * @param  array<string, mixed>  $data  outcome (passed|failed_quarantined), certificate_number, performed_by, completed_at, next_inspection_valid_until, notes
     */
    public function complete(RtiSanitationCycle $cycle, array $data): RtiSanitationCycle
    {
        return DB::transaction(function () use ($cycle, $data): RtiSanitationCycle {
            $cycle = RtiSanitationCycle::query()->lockForUpdate()->findOrFail($cycle->getKey());

            if (! in_array($cycle->status, [SanitationStatus::Scheduled, SanitationStatus::InProgress], true)) {
                throw RtiRuleViolation::because('CYCLE_NOT_OPEN', ['status' => $cycle->status->value]);
            }

            $unit = RtiSerializedUnit::query()->lockForUpdate()->findOrFail($cycle->rti_serialized_unit_id);
            $type = RtiContainerType::query()->findOrFail($unit->rti_container_type_id);
            $outcome = SanitationStatus::from((string) $data['outcome']);
            $completedAt = isset($data['completed_at']) ? Carbon::parse((string) $data['completed_at']) : now();

            if ($outcome === SanitationStatus::Passed) {
                $this->assertCertificate($cycle->cycle_type, $data);
                $this->applyPassed($unit, $type, $cycle, $completedAt, $data);
            } else {
                $this->moveTo($unit, UnitStatus::QuarantinedIncompatible);
            }

            $cycle->update([
                'status' => $outcome === SanitationStatus::Passed ? SanitationStatus::Passed : SanitationStatus::FailedQuarantined,
                'started_at' => $cycle->started_at ?? $completedAt,
                'completed_at' => $completedAt,
                'certificate_number' => $data['certificate_number'] ?? $cycle->certificate_number,
                'performed_by' => $data['performed_by'] ?? $cycle->performed_by,
                'next_inspection_valid_until' => $cycle->cycle_type->isInspection() ? $unit->next_inspection_due_at : null,
                'notes' => $data['notes'] ?? $cycle->notes,
            ]);

            return $cycle;
        });
    }

    /**
     * Units that are waiting for a wash or an inspection, or whose inspection falls due soon; oldest movement first.
     *
     * @param  array<string, mixed>  $filters
     */
    public function queue(array $filters, int $perPage): LengthAwarePaginator
    {
        $horizon = now()->addDays((int) ($filters['due_within_days'] ?? 30))->toDateString();

        return RtiSerializedUnit::query()
            ->with('type')
            ->where(function ($query) use ($horizon): void {
                $query->whereIn('status', [UnitStatus::ReturnedPendingSanitation->value, UnitStatus::InSanitation->value, UnitStatus::QuarantinedIncompatible->value, UnitStatus::InspectionExpired->value])
                    ->orWhere(function ($due) use ($horizon): void {
                        $due->whereNotNull('next_inspection_due_at')->where('next_inspection_due_at', '<=', $horizon)->whereNotIn('status', [UnitStatus::LostBilled->value, UnitStatus::Scrapped->value]);
                    });
            })
            ->when($filters['status'] ?? null, fn ($query, $status) => $query->where('status', $status))
            ->when($filters['rti_container_type_id'] ?? null, fn ($query, $type) => $query->where('rti_container_type_id', $type))
            ->orderBy('last_movement_at')
            ->orderBy('serial_number')
            ->paginate($perPage);
    }

    /**
     * Puts every unit in the house whose periodic inspection ran out into "inspection_expired" (scheduled daily).
     *
     * @return int the number of units flagged
     */
    public function refreshExpiredInspections(?CarbonInterface $on = null): int
    {
        $day = ($on ?? now())->toDateString();
        $flagged = 0;

        $types = RtiContainerType::query()->where('requires_periodic_inspection', true)->pluck('id')->all();

        if ($types === []) {
            return 0;
        }

        RtiSerializedUnit::query()
            ->whereIn('rti_container_type_id', $types)
            ->whereIn('status', [UnitStatus::AvailableClean->value, UnitStatus::InUseInHouse->value, UnitStatus::Maintenance->value])
            ->where(fn ($query) => $query->whereNull('next_inspection_due_at')->orWhere('next_inspection_due_at', '<', $day))
            ->each(function (RtiSerializedUnit $unit) use (&$flagged): void {
                $this->moveTo($unit, UnitStatus::InspectionExpired);
                $flagged++;
            });

        return $flagged;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function applyPassed(RtiSerializedUnit $unit, RtiContainerType $type, RtiSanitationCycle $cycle, CarbonInterface $completedAt, array $data): void
    {
        $unit->cycles_since_last_sanitation = 0;
        $unit->last_sanitized_at = $completedAt;
        $unit->next_sanitation_due_at = null;

        if ($cycle->cycle_type->clearsResidue() || ($cycle->cycle_type === SanitationCycleType::StandardWash && $this->residueIsBenign($unit))) {
            $unit->last_contained_hazard_class = null;
            $unit->allergen_flags = null;
        }

        if ($cycle->cycle_type->isInspection()) {
            $months = $type->inspection_interval_months ?? $cycle->cycle_type->inspectionValidityMonths() ?? 30;
            $unit->last_inspection_at = $completedAt;
            $unit->next_inspection_due_at = isset($data['next_inspection_valid_until'])
                ? Carbon::parse((string) $data['next_inspection_valid_until'])
                : $completedAt->copy()->addMonthsNoOverflow($months);
        }

        $unit->save();
        $this->moveTo($unit, $this->releaseStatus($unit, $type, $completedAt));
    }

    private function releaseStatus(RtiSerializedUnit $unit, RtiContainerType $type, CarbonInterface $on): UnitStatus
    {
        return match (true) {
            $this->inspectionOverdue($unit, $type, $on) => UnitStatus::InspectionExpired,
            $this->useLimitReached($unit, $type) => UnitStatus::ReturnedPendingSanitation,
            default => UnitStatus::AvailableClean,
        };
    }

    private function residueIsBenign(RtiSerializedUnit $unit): bool
    {
        $hazard = strtoupper(trim((string) $unit->last_contained_hazard_class));

        return ($hazard === '' || $hazard === 'FOOD') && ($unit->allergen_flags ?? []) === [];
    }

    private function moveTo(RtiSerializedUnit $unit, UnitStatus $target): void
    {
        $this->lifecycle->assertCanTransition($unit->status, $target, $unit->serial_number);
        $unit->status = $target;
        $unit->save();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertCertificate(SanitationCycleType $type, array $data): void
    {
        if ($type->isInspection() && trim((string) ($data['certificate_number'] ?? '')) === '') {
            throw RtiRuleViolation::because('CERTIFICATE_REQUIRED');
        }
    }

    private function residueLabel(RtiSerializedUnit $unit): ?string
    {
        $parts = array_filter([$unit->last_contained_hazard_class, implode(',', $unit->allergen_flags ?? [])]);

        return $parts === [] ? null : implode(' / ', $parts);
    }
}
