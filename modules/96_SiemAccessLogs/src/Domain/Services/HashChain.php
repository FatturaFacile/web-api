<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Services;

/**
 * SHA-256 hash chaining of append-only records: immutable_hash = SHA256(previous_hash + canonical payload). The payload is serialized as
 * recursively key-sorted JSON, so the same record always hashes to the same value.
 */
final class HashChain
{
    public const GENESIS = '0000000000000000000000000000000000000000000000000000000000000000';

    /**
     * @param  array<string, mixed>  $payload
     */
    public function hash(string $previousHash, array $payload): string
    {
        return hash('sha256', $previousHash.$this->canonicalJson($payload));
    }

    public function canonicalJson(mixed $value): string
    {
        return (string) json_encode($this->canonicalise($value), JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PRESERVE_ZERO_FRACTION);
    }

    private function canonicalise(mixed $value): mixed
    {
        if (! is_array($value)) {
            return $value;
        }

        $mapped = array_map(fn (mixed $item): mixed => $this->canonicalise($item), $value);

        if (! array_is_list($mapped)) {
            ksort($mapped);
        }

        return $mapped;
    }
}
