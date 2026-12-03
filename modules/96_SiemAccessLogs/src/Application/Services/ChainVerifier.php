<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Modules\SiemAccessLogs\Domain\Enums\ChainStatus;
use Modules\SiemAccessLogs\Domain\Services\HashChain;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;

/**
 * Verifies a hash chain end to end: the sequence has no gap (a deleted record), every record points at the hash of the previous one and every hash
 * matches the recomputed hash of its canonical payload (an edited record).
 */
final class ChainVerifier
{
    public function __construct(private readonly HashChain $chain) {}

    /**
     * @param  class-string<UserAccessLog|PersonalDataAccessAuditLog>  $modelClass
     * @return array{status: string, checked: int, head_hash: string|null, broken_at_sequence: int|null, reason: string|null, verified_at: string}
     */
    public function verify(string $modelClass, ?string $tenantId): array
    {
        $chainKey = $tenantId ?? ImmutableLedger::GLOBAL_CHAIN;
        $expectedSequence = 1;
        $previousHash = HashChain::GENESIS;
        $checked = 0;
        $broken = null;
        $reason = null;

        /** @var iterable<Model> $records */
        $records = $modelClass::query()->where('chain_key', $chainKey)->orderBy('chain_sequence')->cursor();

        foreach ($records as $record) {
            /** @var UserAccessLog|PersonalDataAccessAuditLog $record */
            $sequence = (int) $record->chain_sequence;

            if ($sequence !== $expectedSequence) {
                [$broken, $reason] = [$expectedSequence, 'missing_record'];
                break;
            }

            if ($record->previous_hash !== $previousHash) {
                [$broken, $reason] = [$sequence, 'previous_hash_mismatch'];
                break;
            }

            if (! hash_equals($this->chain->hash($previousHash, $record->chainPayload()), (string) $record->immutable_hash)) {
                [$broken, $reason] = [$sequence, 'hash_mismatch'];
                break;
            }

            $previousHash = (string) $record->immutable_hash;
            $expectedSequence++;
            $checked++;
        }

        return [
            'status' => ($broken !== null ? ChainStatus::Broken : ($checked === 0 ? ChainStatus::Empty : ChainStatus::Valid))->value,
            'checked' => $checked,
            'head_hash' => $checked === 0 ? null : $previousHash,
            'broken_at_sequence' => $broken,
            'reason' => $reason,
            'verified_at' => now()->utc()->toIso8601String(),
        ];
    }
}
