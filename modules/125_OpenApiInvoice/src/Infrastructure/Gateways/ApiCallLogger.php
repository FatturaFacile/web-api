<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Infrastructure\Gateways;

use Illuminate\Support\Facades\Log;
use Modules\OpenApiInvoice\Domain\Support\PayloadRedactor;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Throwable;

/**
 * Writes the call log (database, redacted) and the structured application log line. Bearer tokens and signature headers are
 * never part of either. A failure of the logger never fails the call.
 */
final class ApiCallLogger
{
    /**
     * @param  array<array-key, mixed>|null  $request
     * @param  array<array-key, mixed>|null  $response
     */
    public function record(string $method, string $path, string $environment, ?int $status, bool $success, int $attempts, int $durationMs, ?array $request, ?array $response, ?string $error): void
    {
        $context = ['method' => $method, 'path' => $path, 'environment' => $environment, 'status' => $status, 'success' => $success, 'attempts' => $attempts, 'duration_ms' => $durationMs];

        if ($success) {
            Log::debug('openapi-invoice.call', $context);
        } else {
            Log::warning('openapi-invoice.call_failed', $context + ['error' => $error]);
        }

        try {
            OaiApiLog::query()->create([
                'method' => $method,
                'path' => substr($path, 0, 255),
                'environment' => $environment,
                'status_code' => $status,
                'success' => $success,
                'attempts' => $attempts,
                'duration_ms' => $durationMs,
                'request_summary' => $request === null ? null : PayloadRedactor::redact($request),
                'response_summary' => $response === null ? null : PayloadRedactor::redact($response),
                'error_message' => $error,
            ]);
        } catch (Throwable $e) {
            Log::warning('openapi-invoice.call_log_failed', ['error' => $e->getMessage()]);
        }
    }
}
