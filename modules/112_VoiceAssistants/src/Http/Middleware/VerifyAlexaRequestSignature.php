<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Middleware;

use Closure;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Symfony\Component\HttpFoundation\Response;
use Throwable;

/**
 * The checks that Amazon requires of a certified skill endpoint: the certificate chain URL (https, host s3.amazonaws.com, path /echo.api/, port 443),
 * a certificate that is valid now and names echo-api.amazon.com, the signature of the raw body made with its key, a timestamp within 150 seconds
 * and, when configured, the application id of the skill. Switched off by config for local development and tests (voice_assistant.alexa.verify_signature).
 */
final class VerifyAlexaRequestSignature
{
    public function handle(Request $request, Closure $next): Response
    {
        if (! (bool) config('voice_assistant.alexa.verify_signature', true)) {
            return $next($request);
        }

        $failure = $this->failure($request);

        if ($failure !== null) {
            return new JsonResponse(['type' => 'about:blank', 'title' => 'Invalid Alexa request', 'status' => 400, 'detail' => $failure], 400, ['Content-Type' => 'application/problem+json']);
        }

        return $next($request);
    }

    private function failure(Request $request): ?string
    {
        $payload = $request->json()->all();
        $timestamp = (string) data_get($payload, 'request.timestamp', '');
        $tolerance = (int) config('voice_assistant.alexa.timestamp_tolerance_seconds', 150);

        if ($timestamp === '' || abs(now()->getTimestamp() - (int) strtotime($timestamp)) > $tolerance) {
            return 'timestamp';
        }

        $skillId = (string) config('voice_assistant.alexa.skill_id', '');
        $applicationId = (string) (data_get($payload, 'session.application.applicationId') ?? data_get($payload, 'context.System.application.applicationId') ?? '');

        if ($skillId !== '' && ! hash_equals($skillId, $applicationId)) {
            return 'application';
        }

        $chainUrl = (string) $request->header('SignatureCertChainUrl', '');

        if (! $this->isTrustedChainUrl($chainUrl)) {
            return 'certificate_url';
        }

        $pem = $this->certificate($chainUrl);

        if ($pem === null) {
            return 'certificate_unavailable';
        }

        $parsed = @openssl_x509_parse($pem);
        $now = time();

        if (! is_array($parsed) || ($parsed['validFrom_time_t'] ?? PHP_INT_MAX) > $now || ($parsed['validTo_time_t'] ?? 0) < $now) {
            return 'certificate_validity';
        }

        if (! str_contains((string) ($parsed['extensions']['subjectAltName'] ?? ''), 'echo-api.amazon.com')) {
            return 'certificate_subject';
        }

        $key = @openssl_pkey_get_public($pem);
        $sha256 = (string) $request->header('Signature-256', '');
        $signature = base64_decode($sha256 !== '' ? $sha256 : (string) $request->header('Signature', ''), true);

        if ($key === false || $signature === false || $signature === '') {
            return 'signature';
        }

        $verified = openssl_verify($request->getContent(), $signature, $key, $sha256 !== '' ? OPENSSL_ALGO_SHA256 : OPENSSL_ALGO_SHA1);

        return $verified === 1 ? null : 'signature';
    }

    private function isTrustedChainUrl(string $url): bool
    {
        $parts = parse_url($url);

        if (! is_array($parts) || strtolower((string) ($parts['scheme'] ?? '')) !== 'https') {
            return false;
        }

        $path = (string) ($parts['path'] ?? '');
        $normalised = [];

        foreach (explode('/', $path) as $segment) {
            if ($segment === '..') {
                array_pop($normalised);
            } elseif ($segment !== '.') {
                $normalised[] = $segment;
            }
        }

        return strtolower((string) ($parts['host'] ?? '')) === strtolower((string) config('voice_assistant.alexa.certificate_host', 's3.amazonaws.com'))
            && str_starts_with(implode('/', $normalised), (string) config('voice_assistant.alexa.certificate_path_prefix', '/echo.api/'))
            && (! isset($parts['port']) || (int) $parts['port'] === 443);
    }

    private function certificate(string $url): ?string
    {
        $key = 'voice:alexa:certificate:'.sha1($url);
        $cached = Cache::get($key);

        if (is_string($cached) && $cached !== '') {
            return $cached;
        }

        try {
            $response = Http::timeout(5)->get($url);
        } catch (Throwable) {
            return null;
        }

        if (! $response->successful() || ! str_contains($response->body(), 'BEGIN CERTIFICATE')) {
            return null;
        }

        Cache::put($key, $response->body(), now()->addSeconds((int) config('voice_assistant.alexa.certificate_cache_seconds', 3600)));

        return $response->body();
    }
}
