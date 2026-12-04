<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Services\GraphometricEvidenceService;

uses(RefreshDatabase::class);

/**
 * A short pen capture: two strokes, 10 points each, 20 ms apart, moving 10 px a step with a rising pressure.
 *
 * @return list<array{x: int, y: int, pressure: float, t: int, stroke: int, tilt_x: int, tilt_y: int}>
 */
function graphometricStrokes(): array
{
    $points = [];

    foreach ([0, 1] as $stroke) {
        for ($i = 0; $i < 10; $i++) {
            $points[] = ['x' => 10 + $i * 10, 'y' => 20 + $stroke * 30, 'pressure' => 0.2 + $i * 0.05, 't' => $stroke * 400 + $i * 20, 'stroke' => $stroke, 'tilt_x' => 3, 'tilt_y' => 4];
        }
    }

    return $points;
}

it('seals the pen vectors so that the plain data is not in the stored blob and opens them with the same document and signer', function (): void {
    $service = app(GraphometricEvidenceService::class);
    $plain = json_encode(['strokes' => graphometricStrokes()], JSON_THROW_ON_ERROR);
    $document = hash('sha256', 'the contract');

    $sealed = $service->seal($plain, 'tenant-1', $document, 'recipient-1');

    expect($sealed)->toStartWith('v1.')
        ->and(explode('.', $sealed))->toHaveCount(4)
        ->and($sealed)->not->toContain('pressure')
        ->and($service->unseal($sealed, 'tenant-1', $document, 'recipient-1'))->toBe($plain);
});

it('never seals the same data twice in the same way', function (): void {
    $service = app(GraphometricEvidenceService::class);

    expect($service->seal('data', 't', 'd', 'r'))->not->toBe($service->seal('data', 't', 'd', 'r'));
});

it('refuses to open evidence that is bound to another document, signer or company', function (string $tenant, string $document, string $recipient): void {
    $service = app(GraphometricEvidenceService::class);
    $sealed = $service->seal('secret vectors', 'tenant-1', 'doc-hash-1', 'recipient-1');

    expect(fn () => $service->unseal($sealed, $tenant, $document, $recipient))->toThrow(SignatureException::class);
})->with([
    'another document' => ['tenant-1', 'doc-hash-2', 'recipient-1'],
    'another signer' => ['tenant-1', 'doc-hash-1', 'recipient-2'],
    'another company' => ['tenant-2', 'doc-hash-1', 'recipient-1'],
]);

it('refuses a blob that was altered or is not a sealed blob', function (): void {
    $service = app(GraphometricEvidenceService::class);
    $sealed = $service->seal('secret vectors', 't', 'd', 'r');
    $parts = explode('.', $sealed);
    $parts[3] = base64_encode(str_repeat('x', 14));

    expect(fn () => $service->unseal(implode('.', $parts), 't', 'd', 'r'))->toThrow(SignatureException::class)
        ->and(fn () => $service->unseal('plain text', 't', 'd', 'r'))->toThrow(SignatureException::class)
        ->and(fn () => $service->unseal('v2.a.b.c', 't', 'd', 'r'))->toThrow(SignatureException::class);
});

it('uses a dedicated key when one is configured', function (): void {
    $service = app(GraphometricEvidenceService::class);
    $sealed = $service->seal('secret vectors', 't', 'd', 'r');

    config(['electronic_signature.biometric.key' => 'a-dedicated-biometric-secret']);

    expect(fn () => $service->unseal($sealed, 't', 'd', 'r'))->toThrow(SignatureException::class);
});

it('measures the writing: duration, path length, speed, acceleration, pressure and tilt', function (): void {
    $features = app(GraphometricEvidenceService::class)->features(graphometricStrokes());

    expect($features['points'])->toBe(20)
        ->and($features['strokes'])->toBe(2)
        // From t = 0 to the last point of the second stroke at 400 + 180 ms.
        ->and($features['duration_ms'])->toBe(580)
        // Nine steps of 10 px in each of the two strokes; the jump between strokes is not ink.
        ->and($features['path_length'])->toBe(180.0)
        // 10 px every 20 ms.
        ->and($features['average_speed'])->toBe(0.5)
        ->and($features['peak_speed'])->toBe(0.5)
        // The speed is constant inside a stroke.
        ->and($features['average_acceleration'])->toBe(0.0)
        ->and($features['peak_pressure'])->toBe(0.65)
        ->and($features['average_pressure'])->toBe(0.425)
        // The tilt vector (3, 4) has a magnitude of 5 degrees.
        ->and($features['average_tilt'])->toBe(5.0);
});

it('measures an empty capture as nothing', function (): void {
    $features = app(GraphometricEvidenceService::class)->features([]);

    expect($features['points'])->toBe(0)
        ->and($features['duration_ms'])->toBe(0)
        ->and($features['average_speed'])->toBe(0.0)
        ->and($features['average_pressure'])->toBe(0.0);
});
