<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Services;

/**
 * Integrity hash of the Patent Box documentation dossier ("idonea documentazione"): SHA-256 of the canonical JSON of the snapshot (object keys sorted,
 * lists keep their order), so the same content always yields the same hash.
 */
final class DossierIntegrity
{
    /**
     * @param  array<array-key, mixed>  $snapshot
     */
    public function hash(array $snapshot): string
    {
        return hash('sha256', $this->canonicalJson($snapshot));
    }

    /**
     * @param  array<array-key, mixed>  $snapshot
     */
    public function canonicalJson(array $snapshot): string
    {
        return (string) json_encode($this->sorted($snapshot), JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_PRESERVE_ZERO_FRACTION);
    }

    /**
     * @param  array<array-key, mixed>  $snapshot
     */
    public function verify(array $snapshot, string $expectedHash): bool
    {
        return hash_equals($expectedHash, $this->hash($snapshot));
    }

    private function sorted(mixed $value): mixed
    {
        if (! is_array($value)) {
            return $value;
        }

        $sorted = array_map(fn (mixed $item): mixed => $this->sorted($item), $value);

        if (! array_is_list($sorted)) {
            ksort($sorted);
        }

        return $sorted;
    }
}
