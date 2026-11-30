<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\SplitBillingCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ClaimStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\MultiPayerSplitter;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Splits the billed amount of the episode between the payers in order (base insurance, then the supplementary LCA) and the patient: covered quota,
 * deductible (franchigia), co-pay (scoperto), excess over the ceiling (massimale) and the uncovered share. A preview (persist = false) returns the
 * breakdown without saving; saving replaces the draft claims of the episode (invoiced claims are never replaced).
 */
final class SplitBillingHandler
{
    public function __construct(
        private readonly ProcedureFinder $finder,
        private readonly MultiPayerSplitter $splitter,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @return array{procedure_id: string, currency: string, total: float, insurer_total: float, patient_total: float, claims: list<array<string, mixed>>}
     *
     * @throws ClinicException procedure_not_found, no_billable_amount, payer_convention_unknown, claims_already_invoiced
     */
    public function handle(SplitBillingCommand $command): array
    {
        $procedure = $this->finder->find($command->procedureId);
        $totalCents = (int) round((float) $procedure->billable_amount * 100);

        if ($totalCents <= 0) {
            throw ClinicException::because('no_billable_amount');
        }

        $rules = array_map(fn (array $payer): array => $this->rule($payer), $command->payers);
        $result = $this->splitter->split($totalCents, array_map(static fn (array $entry): array => $entry['rule'], $rules));

        $claims = [];

        foreach ($result['claims'] as $index => $claim) {
            $convention = $rules[$index]['convention'];
            $claims[] = [
                'clinic_payer_convention_id' => (string) $convention->id,
                'sequence' => $claim['sequence'],
                'payer_type' => $claim['payer_type'],
                'payer_name' => $claim['payer_name'],
                'gross_amount' => $claim['gross_cents'] / 100,
                'covered_amount' => $claim['covered_cents'] / 100,
                'deductible_amount' => $claim['deductible_cents'] / 100,
                'copay_amount' => $claim['copay_cents'] / 100,
                'excess_amount' => ($claim['excess_cents'] + $claim['uncovered_cents']) / 100,
                'patient_amount' => $claim['patient_cents'] / 100,
                'coverage_rules' => $rules[$index]['rule'],
            ];
        }

        $claims[] = [
            'clinic_payer_convention_id' => null,
            'sequence' => count($claims) + 1,
            'payer_type' => PayerType::SELF_PAY->value,
            'payer_name' => (string) $procedure->patient_reference,
            'gross_amount' => $result['patient_cents'] / 100,
            'covered_amount' => 0.0,
            'deductible_amount' => 0.0,
            'copay_amount' => 0.0,
            'excess_amount' => 0.0,
            'patient_amount' => $result['patient_cents'] / 100,
            'coverage_rules' => null,
        ];

        if ($command->persist) {
            $this->persist($procedure, $claims);
        }

        return [
            'procedure_id' => (string) $procedure->id,
            'currency' => $procedure->currency,
            'total' => $totalCents / 100,
            'insurer_total' => $result['insurer_cents'] / 100,
            'patient_total' => $result['patient_cents'] / 100,
            'claims' => $claims,
        ];
    }

    /**
     * @param  array<string, mixed>  $payer
     * @return array{convention: ClinicPayerConvention, rule: array{payer_type: string, payer_name: string, coverage_percent: float, deductible_remaining: float, copay_percent: float, ceiling_remaining: float|null}}
     */
    private function rule(array $payer): array
    {
        $query = ClinicPayerConvention::query()->where('is_active', true);
        $convention = isset($payer['clinic_payer_convention_id'])
            ? $query->whereKey((string) $payer['clinic_payer_convention_id'])->first()
            : $query->where('code', (string) ($payer['convention_code'] ?? ''))->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')->first();

        if ($convention === null) {
            throw ClinicException::because('payer_convention_unknown');
        }

        return [
            'convention' => $convention,
            'rule' => [
                'payer_type' => $convention->payer_type->value,
                'payer_name' => $convention->name,
                'coverage_percent' => (float) ($payer['coverage_percent'] ?? $convention->coverage_percent),
                'deductible_remaining' => (float) ($payer['deductible_remaining'] ?? $convention->deductible_amount),
                'copay_percent' => (float) ($payer['copay_percent'] ?? $convention->copay_percent),
                'ceiling_remaining' => array_key_exists('ceiling_remaining', $payer) && $payer['ceiling_remaining'] !== null
                    ? (float) $payer['ceiling_remaining']
                    : ($convention->ceiling_amount === null ? null : (float) $convention->ceiling_amount),
            ],
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $claims
     */
    private function persist(SurgicalProcedure $procedure, array $claims): void
    {
        DB::transaction(function () use ($procedure, $claims): void {
            $existing = ClinicInsuranceClaim::query()->where('surgical_procedure_id', $procedure->id)->get();

            if ($existing->contains(static fn (ClinicInsuranceClaim $claim): bool => $claim->status !== ClaimStatus::DRAFT)) {
                throw ClinicException::because('claims_already_invoiced');
            }

            foreach ($existing as $claim) {
                $claim->forceDelete();
            }

            foreach ($claims as $claim) {
                ClinicInsuranceClaim::query()->create($claim + [
                    'tenant_id' => $procedure->tenant_id,
                    'surgical_procedure_id' => $procedure->id,
                    'currency' => $procedure->currency,
                    'status' => ClaimStatus::DRAFT->value,
                ]);
            }

            $this->audit->event('CLAIMS_SPLIT', $procedure, ['claims' => count($claims)]);
        });
    }
}
