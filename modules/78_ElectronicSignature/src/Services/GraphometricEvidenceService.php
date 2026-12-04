<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services;

use Illuminate\Support\Facades\DB;
use Modules\ElectronicSignature\Enums\AuditEvent;
use Modules\ElectronicSignature\Enums\AuthMethod;
use Modules\ElectronicSignature\Enums\ProviderType;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureRecipient;

/**
 * Graphometric advanced electronic signature (eIDAS art. 26, Italian CAD art. 20-21, D.Lgs. 82/2005): the signer writes on a
 * tablet in presence of an operator. The pen vectors (position, pressure, time, tilt) are the biometric evidence: they are
 * sealed with AES-256-GCM under a key derived per company, bound to the SHA-256 of the document through the authenticated
 * data of the cipher (the evidence cannot be moved to another document or signer), and the hash of the sealed blob is written
 * into the hash-chained, time-stamped audit trail. Only a forensic examiner with the key can read the vectors back; they
 * are never returned by the API. The visual signature drawn from the strokes is placed on the document through the built-in
 * engine, which seals the PDF.
 */
final class GraphometricEvidenceService
{
    private const string Version = 'v1';

    public function __construct(
        private readonly SigningService $signing,
        private readonly SignatureAuditService $audit,
        private readonly EnvelopeStorage $storage,
        private readonly PdfSignatureService $pdf,
    ) {}

    /**
     * Records the capture and signs for the recipient.
     *
     * @param  array{strokes: list<array{x: float|int, y: float|int, pressure: float|int, t: float|int, stroke?: int, tilt_x?: float|int|null, tilt_y?: float|int|null}>, canvas: array{width: int, height: int}, device?: array<string, mixed>|null, image?: string|null, consent_terms: bool, consent_legal: bool, identity?: array<string, string>|null}  $capture
     * @return array{status: string, envelope_status: string, features: array<string, float|int>}
     *
     * @throws SignatureException `graphometric_not_required`, `graphometric_requires_native`, `graphometric_too_short`
     */
    public function record(SignatureRecipient $recipient, array $capture, ?string $actorUserId, ?string $ip, ?string $userAgent): array
    {
        $envelope = $recipient->envelope;

        if ($recipient->auth_method !== AuthMethod::GraphometricTablet) {
            throw new SignatureException('graphometric_not_required');
        }

        if ($envelope->provider !== ProviderType::Native) {
            throw new SignatureException('graphometric_requires_native');
        }

        $features = $this->features($capture['strokes']);

        if ($features['points'] < 8 || $features['duration_ms'] < 150) {
            throw new SignatureException('graphometric_too_short');
        }

        $documentHash = $envelope->original_sha256 ?? $this->pdf->sha256($this->storage->working($envelope));
        $sealed = $this->seal(
            (string) json_encode(['recipient' => $recipient->id, 'captured_at' => now()->toIso8601String(), 'canvas' => $capture['canvas'], 'device' => $capture['device'] ?? null, 'strokes' => $capture['strokes']], JSON_THROW_ON_ERROR),
            (string) $recipient->tenant_id,
            $documentHash,
            (string) $recipient->id,
        );

        $recipient->forceFill(['biometric_payload' => $sealed, 'biometric_document_sha256' => $documentHash, 'biometric_captured_at' => now()])->save();

        try {
            $result = $this->signing->sign($recipient, [
                'consent_terms' => $capture['consent_terms'],
                'consent_legal' => $capture['consent_legal'],
                'signature_method' => 'drawn',
                'signature_data' => $capture['image'] ?? $this->render($capture['strokes'], $capture['canvas']),
                'identity' => $capture['identity'] ?? null,
            ], $ip, $userAgent);
        } catch (SignatureException $exception) {
            $recipient->forceFill(['biometric_payload' => null, 'biometric_document_sha256' => null, 'biometric_captured_at' => null])->save();

            throw $exception;
        }

        DB::transaction(function () use ($envelope, $recipient, $documentHash, $sealed, $features, $actorUserId, $ip, $userAgent): void {
            $this->audit->record(
                $envelope,
                AuditEvent::GraphometricCaptured,
                ['type' => 'user', 'id' => $actorUserId, 'ip' => $ip, 'user_agent' => $userAgent],
                $recipient,
                ['features' => $features, 'sealed_sha256' => hash('sha256', $sealed), 'cipher' => 'AES-256-GCM'],
                $documentHash,
            );
        });

        return $result + ['features' => $features];
    }

    /**
     * Opens the sealed vectors, for a forensic examination: the key, the document hash and the recipient have to match the ones
     * the evidence was sealed with.
     *
     * @return array<string, mixed>
     *
     * @throws SignatureException `graphometric_evidence_missing`, `graphometric_evidence_tampered`
     */
    public function open(SignatureRecipient $recipient): array
    {
        if ($recipient->biometric_payload === null || $recipient->biometric_document_sha256 === null) {
            throw new SignatureException('graphometric_evidence_missing', 404);
        }

        $plain = $this->unseal((string) $recipient->biometric_payload, (string) $recipient->tenant_id, (string) $recipient->biometric_document_sha256, (string) $recipient->id);

        return (array) json_decode($plain, true, 512, JSON_THROW_ON_ERROR);
    }

    /**
     * The measures of a capture that characterise the writing: duration, length of the path, speed, acceleration, pressure, tilt.
     *
     * @param  list<array{x: float|int, y: float|int, pressure: float|int, t: float|int, stroke?: int, tilt_x?: float|int|null, tilt_y?: float|int|null}>  $points
     * @return array{points: int, strokes: int, duration_ms: int, path_length: float, average_speed: float, peak_speed: float, average_acceleration: float, average_pressure: float, peak_pressure: float, average_tilt: float}
     */
    public function features(array $points): array
    {
        $strokes = [];
        $length = 0.0;
        $peakSpeed = 0.0;
        $accelerationSum = 0.0;
        $accelerationCount = 0;
        $speedSum = 0.0;
        $speedCount = 0;
        $pressure = 0.0;
        $peakPressure = 0.0;
        $tilt = 0.0;
        $tiltCount = 0;
        $previous = null;
        $previousSpeed = null;

        foreach ($points as $point) {
            $strokes[$point['stroke'] ?? 0] = true;
            $pressure += (float) $point['pressure'];
            $peakPressure = max($peakPressure, (float) $point['pressure']);

            if (isset($point['tilt_x'], $point['tilt_y'])) {
                $tilt += sqrt(((float) $point['tilt_x']) ** 2 + ((float) $point['tilt_y']) ** 2);
                $tiltCount++;
            }

            if ($previous !== null && ($previous['stroke'] ?? 0) === ($point['stroke'] ?? 0)) {
                $dt = (float) $point['t'] - (float) $previous['t'];
                $distance = sqrt(((float) $point['x'] - (float) $previous['x']) ** 2 + ((float) $point['y'] - (float) $previous['y']) ** 2);
                $length += $distance;

                if ($dt > 0) {
                    $speed = $distance / $dt;
                    $speedSum += $speed;
                    $speedCount++;
                    $peakSpeed = max($peakSpeed, $speed);

                    if ($previousSpeed !== null) {
                        $accelerationSum += abs($speed - $previousSpeed) / $dt;
                        $accelerationCount++;
                    }

                    $previousSpeed = $speed;
                }
            } else {
                $previousSpeed = null;
            }

            $previous = $point;
        }

        $times = array_map(static fn (array $point): float => (float) $point['t'], $points);
        $count = count($points);

        return [
            'points' => $count,
            'strokes' => count($strokes),
            'duration_ms' => $count === 0 ? 0 : (int) round(max($times) - min($times)),
            'path_length' => round($length, 2),
            'average_speed' => $speedCount === 0 ? 0.0 : round($speedSum / $speedCount, 4),
            'peak_speed' => round($peakSpeed, 4),
            'average_acceleration' => $accelerationCount === 0 ? 0.0 : round($accelerationSum / $accelerationCount, 4),
            'average_pressure' => $count === 0 ? 0.0 : round($pressure / $count, 4),
            'peak_pressure' => round($peakPressure, 4),
            'average_tilt' => $tiltCount === 0 ? 0.0 : round($tilt / $tiltCount, 4),
        ];
    }

    /**
     * AES-256-GCM with the document hash and the recipient as authenticated data: `v1.<iv>.<tag>.<ciphertext>`, each part base64.
     */
    public function seal(string $plain, string $tenantId, string $documentSha256, string $recipientId): string
    {
        $iv = random_bytes(12);
        $tag = '';
        $cipher = openssl_encrypt($plain, 'aes-256-gcm', $this->key($tenantId), OPENSSL_RAW_DATA, $iv, $tag, $documentSha256.'|'.$recipientId, 16);

        if ($cipher === false) {
            throw new SignatureException('graphometric_encryption_failed', 500);
        }

        return self::Version.'.'.base64_encode($iv).'.'.base64_encode($tag).'.'.base64_encode($cipher);
    }

    /**
     * @throws SignatureException `graphometric_evidence_tampered` when the blob, the document or the signer do not match
     */
    public function unseal(string $sealed, string $tenantId, string $documentSha256, string $recipientId): string
    {
        $parts = explode('.', $sealed);

        if (count($parts) !== 4 || $parts[0] !== self::Version) {
            throw new SignatureException('graphometric_evidence_tampered', 422);
        }

        $plain = openssl_decrypt((string) base64_decode($parts[3], true), 'aes-256-gcm', $this->key($tenantId), OPENSSL_RAW_DATA, (string) base64_decode($parts[1], true), (string) base64_decode($parts[2], true), $documentSha256.'|'.$recipientId);

        if ($plain === false) {
            throw new SignatureException('graphometric_evidence_tampered', 422);
        }

        return $plain;
    }

    /**
     * The key of a company: HKDF of the application (or dedicated) secret with the company as context, so that one company's
     * evidence cannot be opened with another's context.
     */
    private function key(string $tenantId): string
    {
        $secret = (string) (config('electronic_signature.biometric.key') ?: config('app.key'));
        $secret = str_starts_with($secret, 'base64:') ? (string) base64_decode(substr($secret, 7), true) : $secret;

        return hash_hkdf('sha256', $secret, 32, 'electronic-signature-biometric|'.$tenantId);
    }

    /**
     * Draws the strokes as a PNG data URI for the visual signature; the line is thicker where the pen pressed harder.
     *
     * @param  list<array{x: float|int, y: float|int, pressure: float|int, t: float|int, stroke?: int}>  $points
     * @param  array{width: int, height: int}  $canvas
     */
    private function render(array $points, array $canvas): string
    {
        $width = max(100, min(1200, $canvas['width']));
        $height = max(40, min(600, $canvas['height']));
        $image = imagecreatetruecolor($width, $height);
        imagesavealpha($image, true);
        imagealphablending($image, false);
        imagefill($image, 0, 0, (int) imagecolorallocatealpha($image, 255, 255, 255, 127));
        imagealphablending($image, true);
        $ink = (int) imagecolorallocate($image, 15, 23, 42);
        $previous = null;

        foreach ($points as $point) {
            $x = (int) round(max(0, min($canvas['width'], (float) $point['x'])) * $width / max(1, $canvas['width']));
            $y = (int) round(max(0, min($canvas['height'], (float) $point['y'])) * $height / max(1, $canvas['height']));
            imagesetthickness($image, 1 + (int) round(3 * max(0.0, min(1.0, (float) $point['pressure']))));

            if ($previous !== null && $previous['stroke'] === ($point['stroke'] ?? 0)) {
                imageline($image, $previous['px'], $previous['py'], $x, $y, $ink);
            } else {
                imagesetpixel($image, $x, $y, $ink);
            }

            $previous = ['px' => $x, 'py' => $y, 'stroke' => $point['stroke'] ?? 0];
        }

        ob_start();
        imagepng($image);
        $png = (string) ob_get_clean();

        return 'data:image/png;base64,'.base64_encode($png);
    }
}
