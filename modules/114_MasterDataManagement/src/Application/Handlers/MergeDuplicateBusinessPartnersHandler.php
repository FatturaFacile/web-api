<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Handlers;

use App\Models\Contact;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Database\QueryException;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\MasterDataManagement\Application\Commands\MergeDuplicateBusinessPartnersCommand;
use Modules\MasterDataManagement\Application\Services\PartnerRelationReassigner;
use Modules\MasterDataManagement\Application\Services\PartnerSummary;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;
use Modules\MasterDataManagement\Domain\Exceptions\MasterDataException;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;

/**
 * Atomic merge of duplicate partners. Inside ONE database transaction: the survivor and the absorbed partners are locked (`lockForUpdate`, in id order, so
 * two merges never deadlock) and verified to belong to the tenant; the field the user picked from the other side overrides the survivor and every field the
 * survivor leaves empty is filled from the absorbed partners; all references of the absorbed partners are moved to the survivor; each absorbed partner is
 * soft deleted with a pointer to the survivor (`merged_into_partner_id`); a complete audit record and an audit ledger entry are written. Any failure rolls
 * everything back.
 */
final class MergeDuplicateBusinessPartnersHandler
{
    public function __construct(
        private readonly PartnerRelationReassigner $reassigner,
        private readonly AuditLedgerInterface $auditLedger,
    ) {}

    /**
     * @return list<PartnerMergeAuditRecord> one record per absorbed partner
     *
     * @throws MasterDataException
     */
    public function handle(MergeDuplicateBusinessPartnersCommand $command): array
    {
        $absorbedIds = array_values(array_unique($command->absorbedPartnerIds));

        if ($absorbedIds === []) {
            throw new MasterDataException('merge_nothing_to_absorb');
        }

        if (in_array($command->survivorPartnerId, $absorbedIds, true)) {
            throw new MasterDataException('merge_into_itself');
        }

        $allIds = [$command->survivorPartnerId, ...$absorbedIds];
        foreach ($command->fieldResolutions as $field => $sourceId) {
            if (! in_array($field, PartnerSummary::MERGEABLE_FIELDS, true)) {
                throw new MasterDataException('merge_field_not_mergeable', ['field' => $field]);
            }
            if (! in_array($sourceId, $allIds, true)) {
                throw new MasterDataException('merge_resolution_source_invalid', ['field' => $field]);
            }
        }

        try {
            return DB::transaction(fn (): array => $this->merge($command, $absorbedIds, $allIds));
        } catch (QueryException $exception) {
            throw new MasterDataException('merge_reference_blocked', ['detail' => Str::limit($exception->getMessage(), 300)]);
        }
    }

    /**
     * @param  list<string>  $absorbedIds
     * @param  list<string>  $allIds
     * @return list<PartnerMergeAuditRecord>
     */
    private function merge(MergeDuplicateBusinessPartnersCommand $command, array $absorbedIds, array $allIds): array
    {
        $sorted = $allIds;
        sort($sorted);

        $partners = Contact::query()
            ->where('tenant_id', $command->tenantId)
            ->whereNull('merged_into_partner_id')
            ->whereIn('id', $sorted)
            ->orderBy('id')
            ->lockForUpdate()
            ->get()
            ->keyBy(static fn (Contact $partner): string => (string) $partner->getKey());

        if ($partners->count() !== count($allIds)) {
            throw MasterDataException::notFound('partner_not_found');
        }

        /** @var Contact $survivor */
        $survivor = $partners[$command->survivorPartnerId];
        [$updates, $resolutionMap] = $this->resolveFields($survivor, $partners->all(), $absorbedIds, $command->fieldResolutions);

        $records = [];
        $totalRepointed = [];
        foreach ($absorbedIds as $absorbedId) {
            /** @var Contact $absorbed */
            $absorbed = $partners[$absorbedId];
            $snapshot = $this->snapshot($absorbed);

            ['repointed' => $repointed, 'retained' => $retained] = $this->reassigner->reassign($absorbedId, $command->survivorPartnerId);
            $groups = $this->reassigner->classify($repointed);

            $absorbed->forceFill(['merged_into_partner_id' => $command->survivorPartnerId])->saveQuietly();
            $absorbed->delete();

            $records[] = PartnerMergeAuditRecord::create([
                'tenant_id' => $command->tenantId,
                'survivor_partner_id' => $command->survivorPartnerId,
                'absorbed_partner_id' => $absorbedId,
                'absorbed_partner_snapshot' => $snapshot,
                'field_resolution_map' => $resolutionMap,
                'reassigned_invoices_count' => $groups['invoices'],
                'reassigned_orders_count' => $groups['orders'],
                'reassigned_ledger_entries_count' => $groups['ledger_entries'],
                'reassigned_relations_summary' => ['repointed' => $repointed, 'retained' => $retained, 'other' => $groups['other']],
                'executed_by_user_id' => $command->executedByUserId !== null && Str::isUuid($command->executedByUserId) ? $command->executedByUserId : null,
            ]);

            foreach ($repointed as $reference => $count) {
                $totalRepointed[$reference] = ($totalRepointed[$reference] ?? 0) + $count;
            }
        }

        // The absorbed partners are deleted first: the values they held may be covered by unique indexes the survivor is about to take.
        if ($updates !== []) {
            $survivor->fill($updates)->save();
        }

        $this->closeCandidates($command, $absorbedIds);

        $this->auditLedger->record(
            action: 'PARTNERS_MERGED',
            model: $survivor,
            payloadBefore: ['absorbed_partner_ids' => $absorbedIds],
            payloadAfter: ['survivor_partner_id' => $command->survivorPartnerId, 'fields' => array_keys($resolutionMap), 'repointed' => $totalRepointed],
            moduleCode: 'MODULE_145_MDM',
        );

        return $records;
    }

    /**
     * The review queue follows the merge, whichever screen started it: the pending candidates between the merged partners are marked Merge, the other
     * pending candidates of an absorbed partner (which no longer exists) are discarded.
     *
     * @param  list<string>  $absorbedIds
     */
    private function closeCandidates(MergeDuplicateBusinessPartnersCommand $command, array $absorbedIds): void
    {
        $merged = [$command->survivorPartnerId, ...$absorbedIds];
        $executedBy = $command->executedByUserId !== null && Str::isUuid($command->executedByUserId) ? $command->executedByUserId : null;
        $pending = MasterDataDeduplicationCandidate::query()
            ->where('tenant_id', $command->tenantId)
            ->where('resolution_action', ResolutionAction::Pending->value)
            ->where(fn ($query) => $query->whereIn('existing_partner_id', $absorbedIds)->orWhereIn('other_partner_id', $absorbedIds))
            ->get();

        foreach ($pending as $candidate) {
            $between = in_array($candidate->existing_partner_id, $merged, true) && in_array($candidate->other_partner_id, $merged, true);

            $candidate->update([
                'resolution_action' => ($between ? ResolutionAction::Merge : ResolutionAction::Discard)->value,
                'resolved_by_user_id' => $executedBy,
                'resolved_at' => now(),
            ]);
        }
    }

    /**
     * Decides, field by field, which value the survivor ends up with.
     *
     * @param  array<string, Contact>  $partners
     * @param  list<string>  $absorbedIds
     * @param  array<string, string>  $resolutions
     * @return array{0: array<string, mixed>, 1: array<string, array<string, mixed>>} the attributes to write on the survivor and the resolution map of the audit record
     */
    private function resolveFields(Contact $survivor, array $partners, array $absorbedIds, array $resolutions): array
    {
        $survivorId = (string) $survivor->getKey();
        $updates = [];
        $map = [];

        foreach (PartnerSummary::MERGEABLE_FIELDS as $field) {
            $current = $survivor->getAttribute($field);
            $source = $resolutions[$field] ?? null;

            if ($source !== null && $source !== $survivorId && filled($partners[$source]->getAttribute($field))) {
                $value = $partners[$source]->getAttribute($field);
                $map[$field] = $this->entry('absorbed', $source, $current, $value, $field);
                $updates[$field] = $value;

                continue;
            }

            if (blank($current)) {
                foreach ($absorbedIds as $absorbedId) {
                    $value = $partners[$absorbedId]->getAttribute($field);
                    if (filled($value)) {
                        $map[$field] = $this->entry('filled', $absorbedId, $current, $value, $field);
                        $updates[$field] = $value;

                        break;
                    }
                }

                continue;
            }

            if ($source !== null || $this->differs($current, $partners, $absorbedIds, $field)) {
                $map[$field] = $this->entry('survivor', $survivorId, $current, $current, $field);
            }
        }

        return [$updates, $map];
    }

    /**
     * @param  array<string, Contact>  $partners
     * @param  list<string>  $absorbedIds
     */
    private function differs(mixed $current, array $partners, array $absorbedIds, string $field): bool
    {
        foreach ($absorbedIds as $absorbedId) {
            $other = $partners[$absorbedId]->getAttribute($field);
            if (filled($other) && (string) $other !== (string) $current) {
                return true;
            }
        }

        return false;
    }

    /**
     * @return array<string, mixed>
     */
    private function entry(string $winner, string $sourcePartnerId, mixed $before, mixed $after, string $field): array
    {
        $plain = static fn (mixed $value): mixed => match (true) {
            $value instanceof \DateTimeInterface => $value->format(DATE_ATOM),
            in_array($field, ['iban', 'qr_iban'], true) && is_string($value) && $value !== '' => PartnerSummary::mask($value),
            default => $value,
        };

        return ['winner' => $winner, 'source_partner_id' => $sourcePartnerId, 'previous_value' => $plain($before), 'new_value' => $plain($after)];
    }

    /**
     * Complete copy of the absorbed partner for the audit record; the IBANs are masked down to their last four characters.
     *
     * @return array<string, mixed>
     */
    private function snapshot(Contact $partner): array
    {
        $data = $partner->toArray();
        unset($data['iban_bidx'], $data['qr_iban_bidx']);

        foreach (['iban', 'qr_iban'] as $field) {
            if (isset($data[$field]) && is_string($data[$field])) {
                $data[$field] = PartnerSummary::mask($data[$field]);
            }
        }

        return $data;
    }
}
