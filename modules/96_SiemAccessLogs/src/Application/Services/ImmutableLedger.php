<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Domain\Services\HashChain;
use Modules\SiemAccessLogs\Models\PersonalDataAccessAuditLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;
use RuntimeException;

/**
 * Appends records to the SHA-256 hash chain of a tenant (the `global` chain for records of no tenant): each record stores the hash of the previous one
 * and its own, computed over its canonical payload. The unique (chain_key, chain_sequence) index makes two concurrent writers collide instead of forking
 * the chain; the loser retries on the new tail.
 */
final class ImmutableLedger
{
    public const GLOBAL_CHAIN = 'global';

    private const MAX_ATTEMPTS = 6;

    public function __construct(private readonly HashChain $chain) {}

    /**
     * @template TModel of UserAccessLog|PersonalDataAccessAuditLog
     *
     * @param  class-string<TModel>  $modelClass
     * @param  array<string, mixed>  $attributes
     * @return TModel
     */
    public function append(string $modelClass, ?string $tenantId, array $attributes): Model
    {
        $chainKey = $tenantId ?? self::GLOBAL_CHAIN;

        for ($attempt = 1; $attempt <= self::MAX_ATTEMPTS; $attempt++) {
            $tail = $modelClass::query()->where('chain_key', $chainKey)->orderByDesc('chain_sequence')->first(['chain_sequence', 'immutable_hash']);
            $previousHash = $tail instanceof Model ? (string) $tail->getAttribute('immutable_hash') : HashChain::GENESIS;
            $sequence = $tail instanceof Model ? (int) $tail->getAttribute('chain_sequence') + 1 : 1;

            $record = new $modelClass;
            $record->forceFill($attributes + ['occurred_at' => Carbon::now('UTC')]);
            $record->forceFill([
                'id' => (string) Str::uuid7(),
                'tenant_id' => $tenantId,
                'chain_key' => $chainKey,
                'chain_sequence' => $sequence,
                'previous_hash' => $previousHash,
            ]);
            $record->forceFill(['immutable_hash' => $this->chain->hash($previousHash, $record->chainPayload())]);

            try {
                $record->save();
            } catch (UniqueConstraintViolationException) {
                continue;
            }

            return $record;
        }

        throw new RuntimeException('The audit chain tail kept changing: the record could not be appended.');
    }
}
