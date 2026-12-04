<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Exceptions;

/**
 * An error answer of the API (the `{success: false, message, error}` payload) or a transport failure. Transient errors
 * (HTTP 429, 5xx, network) are retried by the transport and by the queued jobs; the others are final for the request.
 */
final class OpenApiGatewayException extends OpenApiInvoiceException
{
    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(
        public readonly int $remoteStatus,
        public readonly string $remoteMessage,
        public readonly ?string $remoteCode = null,
        public readonly array $payload = [],
    ) {
        parent::__construct(self::codeFor($remoteStatus), $remoteMessage, self::httpFor($remoteStatus));
    }

    public function isTransient(): bool
    {
        return $this->remoteStatus === 0 || $this->remoteStatus === 429 || $this->remoteStatus >= 500;
    }

    private static function codeFor(int $status): string
    {
        return match (true) {
            $status === 0 => 'gateway_unreachable',
            $status === 401 => 'gateway_unauthorized',
            $status === 402 => 'gateway_payment_required',
            $status === 403 => 'gateway_forbidden',
            $status === 404 => 'gateway_not_found',
            $status === 409 => 'gateway_conflict',
            $status === 422 => 'gateway_rejected',
            $status === 424 => 'gateway_dependency_failed',
            $status === 429 => 'gateway_rate_limited',
            $status >= 500 => 'gateway_unavailable',
            default => 'gateway_error',
        };
    }

    private static function httpFor(int $status): int
    {
        return match (true) {
            $status === 0 => 503,
            $status === 404 => 404,
            $status === 409 => 409,
            $status === 429 => 429,
            $status >= 500 => 502,
            default => 422,
        };
    }

    protected function extensions(): array
    {
        return [
            'remote_status' => $this->remoteStatus,
            'remote_message' => $this->remoteMessage,
            'remote_code' => $this->remoteCode,
            'remote_errors' => $this->payload['data'] ?? null,
        ];
    }
}
