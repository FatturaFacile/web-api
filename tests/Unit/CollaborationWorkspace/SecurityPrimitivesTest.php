<?php

declare(strict_types=1);

use Modules\CollaborationWorkspace\Infrastructure\Security\JwkToPem;
use Modules\CollaborationWorkspace\Infrastructure\Security\SlackSignatureVerifier;

beforeEach(function (): void {
    config(['collaboration_workspace.slack.signing_secret' => 'slack-signing-secret', 'collaboration_workspace.slack.replay_window_seconds' => 300]);
});

test('a correctly signed Slack request is accepted', function (): void {
    $verifier = new SlackSignatureVerifier;
    $body = '{"type":"event_callback"}';
    $signature = $verifier->sign('slack-signing-secret', '1800000000', $body);

    expect($verifier->failure($signature, '1800000000', $body, 1800000100))->toBeNull();
});

test('a tampered body, a wrong secret, missing headers, a replay and a missing secret are all refused', function (): void {
    $verifier = new SlackSignatureVerifier;
    $body = '{"a":1}';
    $good = $verifier->sign('slack-signing-secret', '1800000000', $body);

    expect($verifier->failure($good, '1800000000', '{"a":2}', 1800000000))->toBe(SlackSignatureVerifier::BadSignature)
        ->and($verifier->failure($verifier->sign('other', '1800000000', $body), '1800000000', $body, 1800000000))->toBe(SlackSignatureVerifier::BadSignature)
        ->and($verifier->failure(null, '1800000000', $body, 1800000000))->toBe(SlackSignatureVerifier::MissingHeaders)
        ->and($verifier->failure($good, 'abc', $body, 1800000000))->toBe(SlackSignatureVerifier::MissingHeaders)
        ->and($verifier->failure($good, '1800000000', $body, 1800000301))->toBe(SlackSignatureVerifier::StaleTimestamp)
        ->and($verifier->failure($good, '1800000000', $body, 1799999600))->toBe(SlackSignatureVerifier::StaleTimestamp);

    config(['collaboration_workspace.slack.signing_secret' => '']);
    expect($verifier->failure($good, '1800000000', $body, 1800000000))->toBe(SlackSignatureVerifier::NotConfigured);
});

test('a JWK is converted to a PEM public key that verifies an RS256 signature', function (): void {
    $key = openssl_pkey_new(['private_key_bits' => 2048, 'private_key_type' => OPENSSL_KEYTYPE_RSA]);
    $details = openssl_pkey_get_details($key);
    $b64 = static fn (string $raw): string => rtrim(strtr(base64_encode($raw), '+/', '-_'), '=');

    $pem = (new JwkToPem)->convert(['kty' => 'RSA', 'n' => $b64($details['rsa']['n']), 'e' => $b64($details['rsa']['e'])]);
    openssl_sign('payload', $signature, $key, OPENSSL_ALGO_SHA256);

    expect($pem)->toContain('BEGIN PUBLIC KEY')
        ->and(openssl_verify('payload', $signature, $pem, OPENSSL_ALGO_SHA256))->toBe(1)
        ->and(openssl_verify('tampered', $signature, $pem, OPENSSL_ALGO_SHA256))->toBe(0);
});

test('a non RSA or incomplete JWK is rejected', function (): void {
    expect(fn () => (new JwkToPem)->convert(['kty' => 'EC']))->toThrow(InvalidArgumentException::class)
        ->and(fn () => (new JwkToPem)->convert(['kty' => 'RSA']))->toThrow(InvalidArgumentException::class);
});
