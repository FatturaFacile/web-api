<?php

declare(strict_types=1);

use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Services\CanonicalManifest;
use Modules\PluginMarketplace\Domain\Services\PluginPackageSigner;
use Modules\PluginMarketplace\Domain\Services\PluginSignatureVerifier;

require_once __DIR__.'/PluginManifestFixture.php';

/**
 * @param  array<string, mixed>  $manifest
 */
function plgVerificationError(array $manifest): ?string
{
    try {
        (new PluginSignatureVerifier)->verify($manifest);

        return null;
    } catch (PluginDomainException $error) {
        return $error->errorCode();
    }
}

test('a signed manifest verifies', function (): void {
    $manifest = plgSignedManifest(plgValidManifest());

    expect(plgVerificationError($manifest))->toBeNull()
        ->and((new PluginSignatureVerifier)->isValid($manifest))->toBeTrue()
        ->and($manifest['package_sha256'])->toMatch('/^[0-9a-f]{64}$/');
});

test('the checksum does not depend on the order of keys or lists', function (): void {
    $manifest = plgValidManifest();
    $shuffled = $manifest;
    $shuffled['required_permissions'] = array_reverse($manifest['required_permissions']);
    $shuffled['config_schema']['properties'] = array_reverse($manifest['config_schema']['properties'], true);

    expect(CanonicalManifest::sha256($shuffled))->toBe(CanonicalManifest::sha256($manifest));
});

test('a changed permission, host or handler breaks the checksum', function (): void {
    $signed = plgSignedManifest(plgValidManifest());

    $permission = $signed;
    $permission['required_permissions'][] = 'WriteGlEntries';

    $host = $signed;
    $host['allowed_outbound_domains'][] = 'evil.example.net';

    $handler = $signed;
    $handler['entry_points']['hooks'][0]['handler'] = 'other-handler';

    $version = $signed;
    $version['version'] = '9.9.9';

    foreach ([$permission, $host, $handler, $version] as $tampered) {
        expect(plgVerificationError($tampered))->toBe('package_checksum_mismatch');
    }
});

test('a recomputed checksum without a matching signature is refused', function (): void {
    $signed = plgSignedManifest(plgValidManifest());
    $tampered = $signed;
    $tampered['allowed_outbound_domains'][] = 'evil.example.net';
    $tampered['package_sha256'] = CanonicalManifest::sha256($tampered);

    expect(plgVerificationError($tampered))->toBe('package_signature_invalid');
});

test('a signature made by another key is refused', function (): void {
    $manifest = plgValidManifest();
    $signer = new PluginPackageSigner;
    $forged = $manifest + $signer->sign($manifest, $signer->keyPair('attacker')['secret']);
    $forged['signature_public_key'] = $signer->keyPair('maintainer')['public'];

    expect(plgVerificationError($forged))->toBe('package_signature_invalid');
});

test('a missing signature, a malformed key and a malformed signature have their own errors', function (): void {
    $signed = plgSignedManifest(plgValidManifest());

    expect(plgVerificationError([...$signed, 'package_signature' => '']))->toBe('package_unsigned')
        ->and(plgVerificationError([...$signed, 'signature_public_key' => 'not base64!']))->toBe('package_public_key_invalid')
        ->and(plgVerificationError([...$signed, 'signature_public_key' => base64_encode('short')]))->toBe('package_public_key_invalid')
        ->and(plgVerificationError([...$signed, 'package_signature' => base64_encode('short')]))->toBe('package_signature_invalid')
        ->and(plgVerificationError([...$signed, 'package_sha256' => 'zz']))->toBe('package_checksum_mismatch');
});
