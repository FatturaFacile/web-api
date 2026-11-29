<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\AdministerEquineMedicationWithDpaAndFeiCheckCommand;
use Modules\EquineVertical\Application\Services\EquineCatalog;
use Modules\EquineVertical\Application\Services\ExpenseRecorder;
use Modules\EquineVertical\Domain\Enums\AdministrationRoute;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Domain\Enums\LotLocation;
use Modules\EquineVertical\Domain\Enums\RevChannel;
use Modules\EquineVertical\Domain\Enums\RevStatus;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\DpaGuard;
use Modules\EquineVertical\Domain\Services\FeiAntidopingCalculator;
use Modules\EquineVertical\Events\EquineMedicationAdministered;
use Modules\EquineVertical\Models\MedicationAdministration;
use Modules\EquineVertical\Models\MedicationLot;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\Substance;

/**
 * Medication administration: DPA / NON-DPA regulatory guard, FEI Clean Sport clearance date, exact milliliter deduction from the clinic or van lot
 * and the regulatory record (REV in Italy, OMedV / Agate in Switzerland).
 */
final class MedicationHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly EquineCatalog $catalog,
        private readonly DpaGuard $dpaGuard,
        private readonly FeiAntidopingCalculator $fei,
        private readonly ExpenseRecorder $expenses,
    ) {}

    /**
     * Dry run of the guards: what the administration would cause, without touching the lot.
     *
     * @return array<string, mixed>
     *
     * @throws EquineException dossier_not_found, substance_not_found
     */
    public function preview(string $dossierId, string $substanceCode, string $route, string $administeredAt): array
    {
        $dossier = PatientDossier::query()->find($dossierId) ?? throw EquineException::because('dossier_not_found', [], 404);
        $substance = $this->catalog->substance($substanceCode);

        return $this->evaluate($dossier, $substance, AdministrationRoute::from($route), new DateTimeImmutable($administeredAt));
    }

    /**
     * @throws EquineException dossier_not_found, substance_not_found, substance_banned_for_dpa, lot_not_found, lot_substance_mismatch, lot_expired, insufficient_lot_volume
     */
    public function administer(AdministerEquineMedicationWithDpaAndFeiCheckCommand $command): MedicationAdministration
    {
        return DB::transaction(function () use ($command): MedicationAdministration {
            $dossier = PatientDossier::query()->whereKey($command->dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);
            $substance = $this->catalog->substance($command->substanceCode);
            $route = AdministrationRoute::from($command->route);
            $at = new DateTimeImmutable($command->administeredAt);
            $outcome = $this->evaluate($dossier, $substance, $route, $at);

            if (! $outcome['allowed']) {
                throw EquineException::because((string) $outcome['blocked_reason_code'], ['substance' => $substance->code]);
            }

            $doseMicro = $this->micro($command->doseMl);
            $lot = $this->lockLot($command->lotId, $substance->code, $doseMicro, $at);
            $lot->update(['ml_remaining' => $this->fromMicro($this->micro((string) $lot->ml_remaining) - $doseMicro)]);

            $administration = MedicationAdministration::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'dossier_id' => (string) $dossier->id,
                'visit_id' => $command->visitId,
                'lot_id' => (string) $lot->id,
                'substance_code' => $substance->code,
                'route' => $route->value,
                'dose_ml' => $this->fromMicro($doseMicro),
                'lot_code' => $lot->lot_code,
                'administered_at' => $at->format('Y-m-d H:i:s'),
                'prescription_note' => $command->prescriptionNote,
                'detection_time_hours' => $outcome['detection_time_hours'],
                'withdrawal_time_hours' => $outcome['withdrawal_time_hours'],
                'fei_antidoping_clearance_at' => $outcome['fei_antidoping_clearance_at'],
                'food_chain_status' => $dossier->food_chain_status->value,
                'meat_withdrawal_until' => $outcome['meat_withdrawal_until'],
                'passport_endorsed' => $outcome['requires_passport_endorsement'],
                'rev_channel' => $outcome['rev_channel'],
                'rev_status' => RevStatus::PENDING->value,
                'administered_by' => $command->userId,
            ]);

            $administration->update(['rev_payload' => $this->registryPayload($dossier, $administration, $lot, $outcome)]);
            $this->updateDossier($dossier, $administration, $outcome);
            $this->expenses->record(
                $dossier,
                ExpenseSource::MEDICATION,
                $lot->product_name.' '.$this->fromMicro($doseMicro).' ml',
                $at->format('Y-m-d'),
                round($doseMicro / 1_000_000 * (float) $lot->unit_cost_per_ml, 2),
                null,
                'medication_administration',
                (string) $administration->id,
            );
            event(new EquineMedicationAdministered((string) $administration->id, (string) $dossier->id, (string) $lot->id, $this->fromMicro($doseMicro), $outcome['rev_channel']));

            return $administration->refresh();
        });
    }

    /**
     * @return array{allowed: bool, blocked_reason_code: string|null, detection_time_hours: int, withdrawal_time_hours: int, fei_antidoping_clearance_at: string, requires_passport_endorsement: bool, essential_withdrawal_days: int|null, meat_withdrawal_until: string|null, rev_channel: string, warnings: list<string>}
     */
    private function evaluate(PatientDossier $dossier, Substance $substance, AdministrationRoute $route, DateTimeImmutable $at): array
    {
        $rules = $this->catalog->rules($substance);
        $fei = $this->fei->calculate($rules, $route, $at);
        $dpa = $this->dpaGuard->evaluate($dossier->food_chain_status, $rules, $at);
        $warnings = [];

        if ($dpa['requires_passport_endorsement']) {
            $warnings[] = 'passport_endorsement_required';
            $warnings[] = 'essential_substance_withdrawal';
        } elseif ($dpa['meat_withdrawal_until'] !== null) {
            $warnings[] = 'food_withdrawal_applies';
        }

        if ($fei['clearance_at'] > $at) {
            $warnings[] = 'fei_clearance_pending';
        }

        return [
            'allowed' => $dpa['allowed'],
            'blocked_reason_code' => $dpa['blocked_reason_code'],
            'detection_time_hours' => $fei['detection_time_hours'],
            'withdrawal_time_hours' => $fei['withdrawal_time_hours'],
            'fei_antidoping_clearance_at' => $fei['clearance_at']->format('Y-m-d H:i:s'),
            'requires_passport_endorsement' => $dpa['requires_passport_endorsement'],
            'essential_withdrawal_days' => $dpa['essential_withdrawal_days'],
            'meat_withdrawal_until' => $dpa['meat_withdrawal_until']?->format('Y-m-d'),
            'rev_channel' => ($dossier->jurisdiction === 'CH' ? RevChannel::OMEDV : RevChannel::REV)->value,
            'warnings' => $warnings,
        ];
    }

    /**
     * The lot nominated by the caller, or the lot of the substance that expires first and still holds the dose (clinic lots before van lots).
     */
    private function lockLot(?string $lotId, string $substanceCode, int $doseMicro, DateTimeImmutable $at): MedicationLot
    {
        if ($lotId === null) {
            $candidates = MedicationLot::query()->where('substance_code', $substanceCode)->orderBy('expires_on')->orderBy('location_type')->get();
            $usable = $candidates->filter(fn (MedicationLot $lot): bool => $this->micro((string) $lot->ml_remaining) >= $doseMicro && ($lot->expires_on === null || $lot->expires_on->toDateString() >= $at->format('Y-m-d')));

            if ($usable->isEmpty()) {
                throw EquineException::because('insufficient_lot_volume');
            }

            $lotId = (string) $usable->firstOrFail()->id;
        }

        $lot = MedicationLot::query()->whereKey($lotId)->lockForUpdate()->first() ?? throw EquineException::because('lot_not_found', [], 404);

        if ($lot->substance_code !== $substanceCode) {
            throw EquineException::because('lot_substance_mismatch');
        }

        if ($lot->expires_on !== null && $lot->expires_on->toDateString() < $at->format('Y-m-d')) {
            throw EquineException::because('lot_expired');
        }

        if ($this->micro((string) $lot->ml_remaining) < $doseMicro) {
            throw EquineException::because('insufficient_lot_volume', ['remaining' => (string) $lot->ml_remaining]);
        }

        return $lot;
    }

    /**
     * The longest clearance date stays on the dossier; an essential substance is endorsed on the passport.
     *
     * @param  array<string, mixed>  $outcome
     */
    private function updateDossier(PatientDossier $dossier, MedicationAdministration $administration, array $outcome): void
    {
        $changes = [];
        $clearance = $administration->fei_antidoping_clearance_at;

        if ($clearance !== null && ($dossier->antidoping_clearance_at === null || $clearance > $dossier->antidoping_clearance_at)) {
            $changes['antidoping_clearance_at'] = $clearance;
        }

        if ($outcome['requires_passport_endorsement']) {
            $endorsements = $dossier->passport_endorsements ?? [];
            $endorsements[] = [
                'substance_code' => $administration->substance_code,
                'annotated_at' => now()->toIso8601String(),
                'administration_id' => (string) $administration->id,
                'withdrawal_days' => $outcome['essential_withdrawal_days'],
            ];
            $changes['passport_endorsements'] = $endorsements;
        }

        if ($changes !== []) {
            $dossier->update($changes);
        }
    }

    /**
     * Payload handed to the regulatory channel: the ClassyFarm / VetInfo (REV) record in Italy, the OMedV / Agate (TVD) treatment journal in Switzerland.
     *
     * @param  array<string, mixed>  $outcome
     * @return array<string, mixed>
     */
    private function registryPayload(PatientDossier $dossier, MedicationAdministration $administration, MedicationLot $lot, array $outcome): array
    {
        return [
            'channel' => $outcome['rev_channel'],
            'animal' => ['ueln' => $dossier->ueln_code, 'microchip' => $dossier->microchip_code, 'passport' => $dossier->passport_number, 'food_chain_status' => $dossier->food_chain_status->value],
            'treatment' => [
                'substance' => $administration->substance_code,
                'product' => $lot->product_name,
                'lot' => $lot->lot_code,
                'route' => $administration->route->value,
                'dose_ml' => (string) $administration->dose_ml,
                'administered_at' => $administration->administered_at->toIso8601String(),
                'meat_withdrawal_until' => $outcome['meat_withdrawal_until'],
                'passport_endorsement' => $outcome['requires_passport_endorsement'],
            ],
            'location' => $lot->location_type === LotLocation::VAN ? 'AMBULATORY_VAN' : 'CLINIC',
        ];
    }

    /** Milliliters as integer microliters, so deductions are exact. */
    private function micro(string $ml): int
    {
        return (int) round((float) $ml * 1_000_000);
    }

    private function fromMicro(int $micro): string
    {
        return number_format($micro / 1_000_000, 3, '.', '');
    }
}
