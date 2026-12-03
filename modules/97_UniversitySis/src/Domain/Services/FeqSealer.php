<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

/**
 * Tamper-evident seal of the digital exam minutes: the SHA-256 of the canonical JSON of the minutes (the lines are sorted by student, the keys by name)
 * together with the metadata of the qualified electronic signature (FEQ) of the commission president. Any change of a grade, a student or the signer
 * changes the hash, so the hash kept on the booklet entries proves the minutes were not altered after the signature.
 */
final class FeqSealer
{
    /**
     * @param  array<string, mixed>  $minutes
     * @param  array<string, mixed>  $signer
     */
    public function seal(array $minutes, array $signer): string
    {
        return hash('sha256', $this->canonical(['minutes' => $minutes, 'signer' => $signer]));
    }

    /**
     * @param  array<string, mixed>  $minutes
     * @param  array<string, mixed>  $signer
     */
    public function verify(string $hash, array $minutes, array $signer): bool
    {
        return hash_equals($hash, $this->seal($minutes, $signer));
    }

    /**
     * @param  array<array-key, mixed>  $value
     */
    public function canonical(array $value): string
    {
        return json_encode($this->sorted($value), JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR);
    }

    /**
     * @param  array<array-key, mixed>  $value
     * @return array<array-key, mixed>
     */
    private function sorted(array $value): array
    {
        foreach ($value as $key => $item) {
            if (is_array($item)) {
                $value[$key] = $this->sorted($item);
            }
        }

        if (! array_is_list($value)) {
            ksort($value);
        }

        return $value;
    }
}
