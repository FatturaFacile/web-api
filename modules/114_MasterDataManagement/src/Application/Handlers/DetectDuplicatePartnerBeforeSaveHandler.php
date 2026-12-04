<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Handlers;

use App\Models\Contact;
use Modules\MasterDataManagement\Application\Queries\DetectDuplicatePartnerBeforeSaveQuery;
use Modules\MasterDataManagement\Application\Services\PartnerDuplicateFinder;
use Modules\MasterDataManagement\Application\Services\PartnerSummary;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;

/**
 * Detects the duplicates of a partner before it is saved: exact VAT / UID / tax code / IBAN / phone / mailbox-domain matches, trigram name similarity and
 * phonetic matches, weighted into a score with explicit reasons. Returns the matches best first; optionally records them in the review queue.
 */
final class DetectDuplicatePartnerBeforeSaveHandler
{
    public function __construct(private readonly PartnerDuplicateFinder $finder) {}

    /**
     * @return list<array<string, mixed>>
     */
    public function handle(DetectDuplicatePartnerBeforeSaveQuery $query): array
    {
        $views = [];

        foreach ($this->finder->find($query->tenantId, $query->payload, $query->excludePartnerId) as ['partner' => $partner, 'match' => $match]) {
            $view = [
                'partner' => PartnerSummary::of($partner),
                'similarity_score_percentage' => $match->similarityScorePercentage,
                'match_reasons' => $match->reasonValues(),
                'name_similarity' => $match->nameSimilarity,
                'candidate_id' => null,
            ];

            if ($query->persist) {
                $view['candidate_id'] = $this->record($query, $partner, $match->similarityScorePercentage, $match->reasonValues());
            }

            $views[] = $view;
        }

        return $views;
    }

    /**
     * @param  list<string>  $reasons
     */
    private function record(DetectDuplicatePartnerBeforeSaveQuery $query, Contact $partner, float $score, array $reasons): string
    {
        $payload = array_intersect_key($query->payload, array_flip(['company_name', 'first_name', 'last_name', 'vat_number', 'uid_number', 'fiscal_code', 'email', 'phone', 'type', 'country']));
        $payload['_fingerprint'] = hash('sha256', json_encode($payload, JSON_THROW_ON_ERROR));

        $existing = MasterDataDeduplicationCandidate::query()
            ->where('tenant_id', $query->tenantId)
            ->where('existing_partner_id', (string) $partner->getKey())
            ->where('source', 'pre_save')
            ->where('resolution_action', ResolutionAction::Pending->value)
            ->get()
            ->first(static fn (MasterDataDeduplicationCandidate $row): bool => ($row->incoming_partner_payload['_fingerprint'] ?? null) === $payload['_fingerprint']);

        if ($existing instanceof MasterDataDeduplicationCandidate) {
            $existing->update(['similarity_score_percentage' => $score, 'match_reasons' => $reasons]);

            return (string) $existing->getKey();
        }

        return (string) MasterDataDeduplicationCandidate::create([
            'tenant_id' => $query->tenantId,
            'existing_partner_id' => (string) $partner->getKey(),
            'incoming_partner_payload' => $payload,
            'similarity_score_percentage' => $score,
            'match_reasons' => $reasons,
            'source' => 'pre_save',
            'resolution_action' => ResolutionAction::Pending->value,
        ])->getKey();
    }
}
