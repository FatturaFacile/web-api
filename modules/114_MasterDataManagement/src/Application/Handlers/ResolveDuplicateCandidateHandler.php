<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\MasterDataManagement\Application\Commands\MergeDuplicateBusinessPartnersCommand;
use Modules\MasterDataManagement\Application\Commands\ResolveDuplicateCandidateCommand;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;
use Modules\MasterDataManagement\Domain\Exceptions\MasterDataException;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;

/**
 * Records the decision on a queue candidate. Merge runs the atomic partner merge (batch candidates only: a pre-save candidate has no second stored partner),
 * KeepBoth and Discard only close the candidate. A merge also closes the other pending candidates of the absorbed partner, which no longer exists.
 */
final class ResolveDuplicateCandidateHandler
{
    public function __construct(private readonly MergeDuplicateBusinessPartnersHandler $merger) {}

    /**
     * @throws MasterDataException
     */
    public function handle(ResolveDuplicateCandidateCommand $command): MasterDataDeduplicationCandidate
    {
        if ($command->action === ResolutionAction::Pending) {
            throw new MasterDataException('resolution_action_invalid');
        }

        return DB::transaction(function () use ($command): MasterDataDeduplicationCandidate {
            $candidate = MasterDataDeduplicationCandidate::query()
                ->where('tenant_id', $command->tenantId)
                ->lockForUpdate()
                ->find($command->candidateId);

            if (! $candidate instanceof MasterDataDeduplicationCandidate) {
                throw MasterDataException::notFound('candidate_not_found');
            }

            if ($candidate->resolution_action !== ResolutionAction::Pending) {
                throw new MasterDataException('candidate_already_resolved');
            }

            if ($command->action === ResolutionAction::Merge) {
                $this->merge($command, $candidate);
            }

            $candidate->update([
                'resolution_action' => $command->action->value,
                'resolved_by_user_id' => $command->executedByUserId !== null && Str::isUuid($command->executedByUserId) ? $command->executedByUserId : null,
                'resolved_at' => now(),
            ]);

            return $candidate->refresh();
        });
    }

    private function merge(ResolveDuplicateCandidateCommand $command, MasterDataDeduplicationCandidate $candidate): void
    {
        if ($candidate->other_partner_id === null) {
            throw new MasterDataException('candidate_not_mergeable');
        }

        $pair = [$candidate->existing_partner_id, $candidate->other_partner_id];
        $survivor = $command->survivorPartnerId ?? $candidate->existing_partner_id;
        if (! in_array($survivor, $pair, true)) {
            throw new MasterDataException('merge_survivor_not_in_candidate');
        }

        $absorbed = $survivor === $pair[0] ? $pair[1] : $pair[0];

        $this->merger->handle(new MergeDuplicateBusinessPartnersCommand($command->tenantId, $survivor, [$absorbed], $command->fieldResolutions, $command->executedByUserId));

        MasterDataDeduplicationCandidate::query()
            ->where('tenant_id', $command->tenantId)
            ->where('id', '!=', $candidate->getKey())
            ->where('resolution_action', ResolutionAction::Pending->value)
            ->where(fn ($query) => $query->where('existing_partner_id', $absorbed)->orWhere('other_partner_id', $absorbed))
            ->update(['resolution_action' => ResolutionAction::Discard->value, 'resolved_at' => now()]);
    }
}
