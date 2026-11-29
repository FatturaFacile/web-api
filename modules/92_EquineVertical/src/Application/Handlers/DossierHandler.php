<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\UpdateCoOwnershipSyndicateSharesCommand;
use Modules\EquineVertical\Application\Commands\UpsertEquinePatientDossierCommand;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\ComplianceCalculator;
use Modules\EquineVertical\Domain\Services\IdentifierValidator;
use Modules\EquineVertical\Domain\Services\OwnershipSharesPolicy;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * Equine dossier: identification, DPA / NON-DPA status (irreversible once NON_DPA) and the syndicate shares (always 100.0000 %).
 */
final class DossierHandler
{
    private const array FIELDS = [
        'owner_customer_id', 'name', 'sex', 'birth_date', 'breed', 'coat_color', 'jurisdiction', 'ueln_code', 'microchip_code', 'passport_number', 'passport_authority',
        'fei_silhouette_markings', 'last_fei_flu_vaccination_date', 'next_fei_flu_due_date', 'last_ehv_vaccination_date', 'next_ehv_due_date', 'last_coggins_test_date',
        'next_coggins_due_date', 'next_deworming_due_date', 'next_dentistry_due_date', 'next_farrier_due_date', 'stall_box_id', 'paddock_id', 'feeding_plan', 'notes',
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly IdentifierValidator $identifiers,
        private readonly ComplianceCalculator $compliance,
        private readonly OwnershipSharesPolicy $sharesPolicy,
    ) {}

    /**
     * @throws EquineException dossier_not_found, invalid_ueln, invalid_microchip, ueln_in_use
     */
    public function upsert(UpsertEquinePatientDossierCommand $command): PatientDossier
    {
        return DB::transaction(function () use ($command): PatientDossier {
            $data = array_intersect_key($command->attributes, array_flip(self::FIELDS));
            $dossier = $command->dossierId === null
                ? null
                : (PatientDossier::query()->whereKey($command->dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404));

            $this->assertIdentifiers($data, $dossier);
            $data = $this->withDerivedDeadlines($data);

            if ($dossier === null) {
                $status = FoodChainStatus::tryFrom((string) ($command->attributes['food_chain_status'] ?? '')) ?? FoodChainStatus::DPA;

                return PatientDossier::query()->create($data + [
                    'tenant_id' => (string) $this->tenantContext->getTenantId(),
                    'food_chain_status' => $status->value,
                    'food_chain_locked_at' => $status === FoodChainStatus::NON_DPA ? now() : null,
                    'passport_endorsements' => [],
                ])->refresh();
            }

            $dossier->update($data);

            return $dossier->refresh();
        });
    }

    /**
     * DPA can become NON_DPA once; NON_DPA is a legal lock that can never be reverted.
     *
     * @throws EquineException dossier_not_found, food_chain_locked
     */
    public function setFoodChainStatus(string $dossierId, FoodChainStatus $status): PatientDossier
    {
        return DB::transaction(function () use ($dossierId, $status): PatientDossier {
            $dossier = PatientDossier::query()->whereKey($dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);

            if ($dossier->food_chain_status === $status) {
                return $dossier;
            }

            if ($dossier->food_chain_status === FoodChainStatus::NON_DPA) {
                throw EquineException::because('food_chain_locked');
            }

            $dossier->update(['food_chain_status' => $status->value, 'food_chain_locked_at' => $status === FoodChainStatus::NON_DPA ? now() : null]);

            return $dossier->refresh();
        });
    }

    /**
     * Replaces the shares in force: the previous ones end yesterday (or are removed when they started today) so billing of past periods stays exact.
     *
     * @return list<CoOwnershipShare>
     *
     * @throws EquineException dossier_not_found, shares_must_total_100, duplicate_owner
     */
    public function updateShares(UpdateCoOwnershipSyndicateSharesCommand $command): array
    {
        $this->sharesPolicy->assertTotals100(array_column($command->shares, 'ownership_percentage'));
        $owners = array_column($command->shares, 'owner_customer_id');

        if (count($owners) !== count(array_unique($owners))) {
            throw EquineException::because('duplicate_owner');
        }

        return DB::transaction(function () use ($command): array {
            $dossier = PatientDossier::query()->whereKey($command->dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);
            $today = now()->toDateString();

            CoOwnershipShare::query()->where('equine_patient_dossier_id', $dossier->id)->whereNull('valid_to')->get()->each(function (CoOwnershipShare $share) use ($today): void {
                if ($share->valid_from->toDateString() >= $today) {
                    $share->delete();

                    return;
                }

                $share->update(['valid_to' => now()->subDay()->toDateString()]);
            });

            $created = [];

            foreach ($command->shares as $row) {
                $created[] = CoOwnershipShare::query()->create([
                    'tenant_id' => (string) $this->tenantContext->getTenantId(),
                    'equine_patient_dossier_id' => (string) $dossier->id,
                    'owner_customer_id' => $row['owner_customer_id'],
                    'ownership_percentage' => number_format((float) $row['ownership_percentage'], 4, '.', ''),
                    'is_syndicate_manager' => (bool) ($row['is_syndicate_manager'] ?? false),
                    'valid_from' => $row['valid_from'] ?? $today,
                    'valid_to' => $row['valid_to'] ?? null,
                ]);
            }

            return $created;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws EquineException
     */
    private function assertIdentifiers(array $data, ?PatientDossier $dossier): void
    {
        $ueln = $data['ueln_code'] ?? null;
        $chip = $data['microchip_code'] ?? null;

        if ($ueln !== null && ! $this->identifiers->isValidUeln((string) $ueln)) {
            throw EquineException::because('invalid_ueln');
        }

        if ($chip !== null && ! $this->identifiers->isValidMicrochip((string) $chip)) {
            throw EquineException::because('invalid_microchip');
        }

        if ($ueln !== null && PatientDossier::query()->where('ueln_code', $ueln)->when($dossier !== null, static fn ($query) => $query->whereKeyNot($dossier?->id))->exists()) {
            throw EquineException::because('ueln_in_use');
        }
    }

    /**
     * The next due dates follow the last vaccination / test dates unless the caller sets them explicitly.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function withDerivedDeadlines(array $data): array
    {
        $rules = [
            'last_fei_flu_vaccination_date' => ['next_fei_flu_due_date', fn (DateTimeImmutable $last): DateTimeImmutable => $this->compliance->nextFluDue($last)],
            'last_ehv_vaccination_date' => ['next_ehv_due_date', fn (DateTimeImmutable $last): DateTimeImmutable => $this->compliance->nextEhvDue($last)],
            'last_coggins_test_date' => ['next_coggins_due_date', fn (DateTimeImmutable $last): DateTimeImmutable => $this->compliance->nextCogginsDue($last)],
        ];

        foreach ($rules as $last => [$next, $calculate]) {
            if (! empty($data[$last]) && empty($data[$next])) {
                $data[$next] = $calculate(new DateTimeImmutable((string) $data[$last]))->format('Y-m-d');
            }
        }

        return $data;
    }
}
