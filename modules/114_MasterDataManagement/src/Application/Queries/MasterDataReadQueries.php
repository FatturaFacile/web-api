<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Queries;

use App\Models\Contact;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Modules\MasterDataManagement\Application\Services\PartnerRelationReassigner;
use Modules\MasterDataManagement\Application\Services\PartnerSummary;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;
use Modules\MasterDataManagement\Domain\Exceptions\MasterDataException;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;

/**
 * Read side of the master data module: the deduplication queue, the merge audit log and the merge wizard preview.
 */
final class MasterDataReadQueries
{
    public function __construct(private readonly PartnerRelationReassigner $reassigner) {}

    /**
     * @param  array<string, mixed>  $filters  resolution_action, source, min_score, partner_id
     * @return LengthAwarePaginator<int, MasterDataDeduplicationCandidate>
     */
    public function candidates(string $tenantId, array $filters, int $perPage): LengthAwarePaginator
    {
        $action = isset($filters['resolution_action']) ? ResolutionAction::tryFrom((string) $filters['resolution_action']) : null;

        return MasterDataDeduplicationCandidate::query()
            ->where('tenant_id', $tenantId)
            ->when($action !== null, fn ($query) => $query->where('resolution_action', $action?->value))
            ->when(! empty($filters['source']), fn ($query) => $query->where('source', (string) $filters['source']))
            ->when(isset($filters['min_score']) && is_numeric($filters['min_score']), fn ($query) => $query->where('similarity_score_percentage', '>=', (float) $filters['min_score']))
            ->when(! empty($filters['partner_id']), fn ($query) => $query->where(fn ($q) => $q->where('existing_partner_id', (string) $filters['partner_id'])->orWhere('other_partner_id', (string) $filters['partner_id'])))
            ->orderByDesc('similarity_score_percentage')
            ->orderBy('id')
            ->paginate($perPage);
    }

    /**
     * The partners (also soft deleted ones: an absorbed partner stays readable for the audit) of a page of candidates or audit records, summarised, by id.
     *
     * @param  Collection<int, string|null>  $ids
     * @return array<string, array<string, mixed>>
     */
    public function partnerSummaries(string $tenantId, Collection $ids): array
    {
        $unique = $ids->filter()->unique()->values();
        if ($unique->isEmpty()) {
            return [];
        }

        $summaries = [];
        foreach (Contact::withTrashed()->where('tenant_id', $tenantId)->whereIn('id', $unique->all())->get() as $partner) {
            $summaries[(string) $partner->getKey()] = PartnerSummary::of($partner);
        }

        return $summaries;
    }

    /**
     * @param  array<string, mixed>  $filters  survivor_partner_id, absorbed_partner_id
     * @return LengthAwarePaginator<int, PartnerMergeAuditRecord>
     */
    public function mergeAudits(string $tenantId, array $filters, int $perPage): LengthAwarePaginator
    {
        return PartnerMergeAuditRecord::query()
            ->where('tenant_id', $tenantId)
            ->when(! empty($filters['survivor_partner_id']), fn ($query) => $query->where('survivor_partner_id', (string) $filters['survivor_partner_id']))
            ->when(! empty($filters['absorbed_partner_id']), fn ($query) => $query->where('absorbed_partner_id', (string) $filters['absorbed_partner_id']))
            ->orderByDesc('created_at')
            ->orderByDesc('id')
            ->paginate($perPage);
    }

    /**
     * Step 1 and 2 of the merge wizard: every partner side by side with the documents that would move and every mergeable field.
     *
     * @param  list<string>  $partnerIds
     * @return list<array<string, mixed>>
     *
     * @throws MasterDataException
     */
    public function mergePreview(string $tenantId, array $partnerIds): array
    {
        $partners = Contact::query()->where('tenant_id', $tenantId)->whereNull('merged_into_partner_id')->whereIn('id', $partnerIds)->get()->keyBy(static fn (Contact $p): string => (string) $p->getKey());

        if ($partners->count() !== count(array_unique($partnerIds))) {
            throw MasterDataException::notFound('partner_not_found');
        }

        $preview = [];
        foreach ($partnerIds as $id) {
            $partner = $partners[$id];
            $links = $this->reassigner->preview($id);
            $groups = $this->reassigner->classify($links);

            $preview[] = [
                'partner' => PartnerSummary::of($partner),
                'fields' => PartnerSummary::fields($partner),
                'linked_documents' => [
                    'invoices' => $groups['invoices'],
                    'orders' => $groups['orders'],
                    'ledger_entries' => $groups['ledger_entries'],
                    'other' => $groups['other'],
                    'contacts' => $links['contact_persons.contact_id'] ?? $links['contact_people.contact_id'] ?? 0,
                    'addresses' => $links['contact_addresses.contact_id'] ?? 0,
                ],
                'references' => $links,
            ];
        }

        return $preview;
    }
}
