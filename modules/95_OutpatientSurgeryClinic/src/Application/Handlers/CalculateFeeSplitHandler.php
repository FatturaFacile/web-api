<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\CalculateFeeSplitCommand;
use Modules\OutpatientSurgeryClinic\Application\Commands\ReconcileFeesCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\FeeSplitCalculator;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;
use Modules\OutpatientSurgeryClinic\Models\FeeSplitRule;

/**
 * Calculates the fee split of the surgical team of a procedure from the configured rules (the rule of the tariff code first, then the general rule of
 * the role): percentage of the distributable base or fixed tariff per procedure, with the room rental and the consumable materials deducted when the
 * rule says so; the clinic keeps the remainder. A split that already paid something out is locked.
 */
final class CalculateFeeSplitHandler
{
    public function __construct(
        private readonly ProcedureFinder $finder,
        private readonly FeeSplitCalculator $calculator,
        private readonly ReconcileFeesHandler $reconciler,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @return Collection<int, DoctorFeeSplit>
     *
     * @throws ClinicException procedure_not_found, no_billable_amount, no_fee_rules, fee_split_locked, fee_split_exceeds_total
     */
    public function handle(CalculateFeeSplitCommand $command): Collection
    {
        $procedure = $this->finder->find($command->procedureId);
        $grossCents = (int) round((float) $procedure->billable_amount * 100);

        if ($grossCents <= 0) {
            throw ClinicException::because('no_billable_amount');
        }

        $staff = [
            FeeRole::LEAD_SURGEON->value => $procedure->lead_surgeon_id,
            FeeRole::ASSISTANT_SURGEON->value => $procedure->assistant_surgeon_id,
            FeeRole::ANESTHESIOLOGIST->value => $procedure->anesthesiologist_id,
        ];

        $rules = [];

        foreach ($staff as $role => $memberId) {
            if ($memberId === null) {
                continue;
            }

            $rule = $this->ruleFor($role, $procedure->tariff_code);

            if ($rule !== null) {
                $rules[] = [
                    'role' => $role,
                    'rule_type' => $rule->rule_type->value,
                    'rule_value' => (float) $rule->rule_value,
                    'deduct_room_rental' => $rule->deduct_room_rental,
                    'deduct_materials' => $rule->deduct_materials,
                ];
            }
        }

        if ($rules === []) {
            throw ClinicException::because('no_fee_rules');
        }

        $shares = $this->calculator->split($grossCents, (int) round((float) $procedure->room_rental_amount * 100), (int) round((float) $procedure->materials_amount * 100), $rules);

        $splits = DB::transaction(function () use ($procedure, $shares, $staff): Collection {
            $existing = DoctorFeeSplit::query()->where('surgical_procedure_id', $procedure->id)->get();

            if ($existing->contains(static fn (DoctorFeeSplit $split): bool => (float) $split->settled_amount > 0)) {
                throw ClinicException::because('fee_split_locked');
            }

            foreach ($existing as $split) {
                $split->forceDelete();
            }

            foreach ($shares as $share) {
                DoctorFeeSplit::query()->create([
                    'tenant_id' => $procedure->tenant_id,
                    'surgical_procedure_id' => $procedure->id,
                    'clinic_staff_member_id' => $staff[$share['role']] ?? null,
                    'role' => $share['role'],
                    'rule_type' => $share['rule_type'],
                    'rule_value' => $share['rule_value'],
                    'gross_amount' => $share['gross_cents'] / 100,
                    'room_rental_deduction' => $share['room_rental_deduction_cents'] / 100,
                    'materials_deduction' => $share['materials_deduction_cents'] / 100,
                    'accrued_amount' => $share['accrued_cents'] / 100,
                    'collected_amount' => 0,
                    'settled_amount' => 0,
                    'status' => FeeStatus::ACCRUED->value,
                    'currency' => $procedure->currency,
                ]);
            }

            $this->audit->event('FEE_SPLIT_CALCULATED', $procedure, ['gross' => $procedure->billable_amount, 'shares' => count($shares)]);

            return DoctorFeeSplit::query()->where('surgical_procedure_id', $procedure->id)->get();
        });

        $this->reconciler->handle(new ReconcileFeesCommand((string) $procedure->id));

        return DoctorFeeSplit::query()->where('surgical_procedure_id', $procedure->id)->get();
    }

    private function ruleFor(string $role, ?string $tariffCode): ?FeeSplitRule
    {
        $rules = FeeSplitRule::query()->where('role', $role)->where('is_active', true)->get();

        return ($tariffCode !== null ? $rules->firstWhere('tariff_code', $tariffCode) : null) ?? $rules->first(static fn (FeeSplitRule $rule): bool => $rule->tariff_code === null);
    }
}
