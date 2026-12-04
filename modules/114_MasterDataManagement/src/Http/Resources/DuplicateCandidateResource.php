<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;

/**
 * A candidate of the deduplication review queue with the summaries of the partners it involves.
 *
 * @property MasterDataDeduplicationCandidate $resource
 */
final class DuplicateCandidateResource extends JsonResource
{
    /**
     * @var array<string, array<string, mixed>>
     */
    private array $partners = [];

    /**
     * @param  array<string, array<string, mixed>>  $partners  partner summaries by id
     */
    public function withPartners(array $partners): self
    {
        $this->partners = $partners;

        return $this;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $candidate = $this->resource;

        return [
            'id' => $candidate->id,
            'existing_partner_id' => $candidate->existing_partner_id,
            'other_partner_id' => $candidate->other_partner_id,
            'existing_partner' => $this->partners[$candidate->existing_partner_id] ?? null,
            'other_partner' => $candidate->other_partner_id !== null ? ($this->partners[$candidate->other_partner_id] ?? null) : null,
            'incoming_partner_payload' => array_diff_key($candidate->incoming_partner_payload, ['_fingerprint' => true]),
            'similarity_score_percentage' => $candidate->similarity_score_percentage,
            'match_reasons' => $candidate->match_reasons,
            'source' => $candidate->source,
            'resolution_action' => $candidate->resolution_action->value,
            'resolved_by_user_id' => $candidate->resolved_by_user_id,
            'resolved_at' => $candidate->resolved_at?->toIso8601String(),
            'created_at' => $candidate->created_at?->toIso8601String(),
        ];
    }
}
