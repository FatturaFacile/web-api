<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use SodiumException;

/**
 * Verifies a catalog entry before an installation or an upgrade: the SHA-256 of the canonical manifest must equal the published checksum (integrity) and
 * the Ed25519 detached signature of that checksum must verify under the publisher public key (authenticity, libsodium). A tampered or unsigned entry is
 * refused with a domain error and nothing is installed.
 */
final class PluginSignatureVerifier
{
    /**
     * @param  array<string, mixed>  $manifest  the manifest fields plus package_sha256, signature_public_key and package_signature
     *
     * @throws PluginDomainException package_checksum_mismatch, package_unsigned, package_public_key_invalid, package_signature_invalid
     */
    public function verify(array $manifest): void
    {
        $published = strtolower((string) ($manifest['package_sha256'] ?? ''));
        $actual = CanonicalManifest::sha256($manifest);

        if (preg_match('/^[0-9a-f]{64}$/', $published) !== 1 || ! hash_equals($actual, $published)) {
            throw PluginDomainException::because('package_checksum_mismatch', ['plugin_id' => (string) ($manifest['plugin_id'] ?? '')]);
        }

        $signature = trim((string) ($manifest['package_signature'] ?? ''));

        if ($signature === '') {
            throw PluginDomainException::because('package_unsigned', ['plugin_id' => (string) ($manifest['plugin_id'] ?? '')]);
        }

        $publicKey = base64_decode(trim((string) ($manifest['signature_public_key'] ?? '')), true);

        if ($publicKey === false || strlen($publicKey) !== SODIUM_CRYPTO_SIGN_PUBLICKEYBYTES) {
            throw PluginDomainException::because('package_public_key_invalid', ['plugin_id' => (string) ($manifest['plugin_id'] ?? '')]);
        }

        $raw = base64_decode($signature, true);

        if ($raw === false || strlen($raw) !== SODIUM_CRYPTO_SIGN_BYTES) {
            throw PluginDomainException::because('package_signature_invalid', ['plugin_id' => (string) ($manifest['plugin_id'] ?? '')]);
        }

        try {
            $valid = sodium_crypto_sign_verify_detached($raw, $actual, $publicKey);
        } catch (SodiumException) {
            $valid = false;
        }

        if (! $valid) {
            throw PluginDomainException::because('package_signature_invalid', ['plugin_id' => (string) ($manifest['plugin_id'] ?? '')]);
        }
    }

    /**
     * @param  array<string, mixed>  $manifest
     */
    public function isValid(array $manifest): bool
    {
        try {
            $this->verify($manifest);

            return true;
        } catch (PluginDomainException) {
            return false;
        }
    }
}
