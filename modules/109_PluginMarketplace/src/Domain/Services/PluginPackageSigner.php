<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

/**
 * Publisher side of the signature: computes the checksum of a manifest and signs it with an Ed25519 secret key. Used by the catalog seeder, the scaffold
 * documentation and the tests; the secret key of a publisher never enters the application.
 */
final class PluginPackageSigner
{
    /**
     * @return array{public: string, secret: string} base64 encoded Ed25519 key pair; a seed makes it deterministic (demo and test keys only)
     */
    public function keyPair(?string $seed = null): array
    {
        $pair = sodium_crypto_sign_seed_keypair($seed === null ? random_bytes(SODIUM_CRYPTO_SIGN_SEEDBYTES) : hash('sha256', $seed, true));

        return [
            'public' => base64_encode(sodium_crypto_sign_publickey($pair)),
            'secret' => base64_encode(sodium_crypto_sign_secretkey($pair)),
        ];
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return array{package_sha256: string, signature_public_key: string, package_signature: string}
     */
    public function sign(array $manifest, string $secretKeyBase64): array
    {
        $secret = (string) base64_decode($secretKeyBase64, true);
        $digest = CanonicalManifest::sha256($manifest);

        return [
            'package_sha256' => $digest,
            'signature_public_key' => base64_encode(sodium_crypto_sign_publickey_from_secretkey($secret)),
            'package_signature' => base64_encode(sodium_crypto_sign_detached($digest, $secret)),
        ];
    }
}
