<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Application\Queries\DossierQueries;
use Modules\EquineVertical\Application\Services\SyndicateBillingPlanner;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * @mixin PatientDossier
 */
final class DossierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $date = static fn (mixed $value): ?string => $value?->toDateString();
        $planner = app(SyndicateBillingPlanner::class);

        return [
            'id' => $this->id,
            'name' => $this->name,
            'sex' => $this->sex->value,
            'birth_date' => $date($this->birth_date),
            'breed' => $this->breed,
            'coat_color' => $this->coat_color,
            'jurisdiction' => $this->jurisdiction,
            'owner_customer_id' => $this->owner_customer_id,
            'ueln_code' => $this->ueln_code,
            'microchip_code' => $this->microchip_code,
            'passport_number' => $this->passport_number,
            'passport_authority' => $this->passport_authority?->value,
            'food_chain_status' => $this->food_chain_status->value,
            'food_chain_locked' => $this->food_chain_status === FoodChainStatus::NON_DPA,
            'fei_silhouette_markings' => $this->fei_silhouette_markings,
            'last_fei_flu_vaccination_date' => $date($this->last_fei_flu_vaccination_date),
            'next_fei_flu_due_date' => $date($this->next_fei_flu_due_date),
            'last_ehv_vaccination_date' => $date($this->last_ehv_vaccination_date),
            'next_ehv_due_date' => $date($this->next_ehv_due_date),
            'last_coggins_test_date' => $date($this->last_coggins_test_date),
            'next_coggins_due_date' => $date($this->next_coggins_due_date),
            'next_deworming_due_date' => $date($this->next_deworming_due_date),
            'next_dentistry_due_date' => $date($this->next_dentistry_due_date),
            'next_farrier_due_date' => $date($this->next_farrier_due_date),
            'stall_box_id' => $this->stall_box_id,
            'paddock_id' => $this->paddock_id,
            'feeding_plan' => $this->feeding_plan,
            'passport_endorsements' => $this->passport_endorsements ?? [],
            'antidoping_clearance_at' => $this->antidoping_clearance_at?->toIso8601String(),
            'notes' => $this->notes,
            'shares' => $this->whenLoaded('shares', fn (): array => $this->shares
                ->filter(static fn (CoOwnershipShare $share): bool => $share->valid_to === null || $share->valid_to->isFuture() || $share->valid_to->isToday())
                ->map(static fn (CoOwnershipShare $share): array => [
                    'id' => $share->id,
                    'owner_customer_id' => $share->owner_customer_id,
                    'owner_name' => $planner->ownerName($share->owner),
                    'ownership_percentage' => (string) $share->ownership_percentage,
                    'is_syndicate_manager' => $share->is_syndicate_manager,
                    'valid_from' => $share->valid_from->toDateString(),
                    'valid_to' => $share->valid_to?->toDateString(),
                ])->values()->all()),
            'compliance' => app(DossierQueries::class)->complianceOf($this->resource),
            'visits' => $this->whenLoaded('visits', fn () => VisitResource::collection($this->visits)),
            'medications' => $this->whenLoaded('medications', fn () => MedicationResource::collection($this->medications)),
            'farrier_logs' => $this->whenLoaded('farrierLogs', fn () => FarrierLogResource::collection($this->farrierLogs)),
            'reproduction_cycles' => $this->whenLoaded('reproductionCycles', fn () => CycleResource::collection($this->reproductionCycles)),
            'unbilled_total_net' => $this->when($this->resource->offsetExists('unbilled_total_net'), fn (): mixed => $this->resource->getAttribute('unbilled_total_net')),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
