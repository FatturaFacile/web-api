<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Services;

/**
 * Integrity hash of a timesheet signature: SHA-256 over the signed figures, the role, the signer and the signature time. Changing any signed figure
 * afterwards makes the hash fail the verification.
 */
final class SignatureHasher
{
    /**
     * @param  array<string, scalar|null>  $figures
     */
    public function hash(array $figures, string $role, string $signerId, string $signedAtIso): string
    {
        ksort($figures);

        return hash('sha256', json_encode(['figures' => $figures, 'role' => $role, 'signer' => $signerId, 'signed_at' => $signedAtIso], JSON_THROW_ON_ERROR | JSON_UNESCAPED_SLASHES));
    }

    /**
     * @param  array<string, scalar|null>  $figures
     */
    public function verify(string $hash, array $figures, string $role, string $signerId, string $signedAtIso): bool
    {
        return hash_equals($hash, $this->hash($figures, $role, $signerId, $signedAtIso));
    }
}
