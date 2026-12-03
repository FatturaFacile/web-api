<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use Illuminate\Http\JsonResponse;
use RuntimeException;

/**
 * A request or task refused by a scale guardrail (rate limit, quota, payload size, unknown resource). The message is localized from lang/scalability.php
 * and the exception renders itself as an RFC 7807 problem document.
 */
final class ScalabilityException extends RuntimeException
{
    /**
     * @param  array<string, scalar>  $replace
     */
    private function __construct(public readonly string $errorKey, public readonly int $status, array $replace = [], public readonly ?int $retryAfter = null)
    {
        parent::__construct((string) __('scalability.errors.'.$errorKey, $replace));
    }

    public static function rateLimited(int $retryAfter): self
    {
        return new self('rate_limited', 429, ['seconds' => $retryAfter], $retryAfter);
    }

    public static function concurrentLimit(int $limit): self
    {
        return new self('concurrent_limit', 429, ['limit' => $limit], 15);
    }

    public static function queueFull(int $limit): self
    {
        return new self('queue_full', 429, ['limit' => $limit], 30);
    }

    public static function payloadTooLarge(int $kb): self
    {
        return new self('payload_too_large', 413, ['kb' => $kb]);
    }

    public static function batchTooLarge(int $rows): self
    {
        return new self('batch_too_large', 413, ['rows' => $rows]);
    }

    public static function exportTooLarge(int $rows): self
    {
        return new self('export_too_large', 422, ['rows' => $rows]);
    }

    public static function streamTooLarge(int $rows): self
    {
        return new self('stream_too_large', 422, ['rows' => $rows]);
    }

    public static function unknownResource(string $resource): self
    {
        return new self('unknown_resource', 404, ['resource' => $resource]);
    }

    public static function unknownFormat(string $format): self
    {
        return new self('unknown_format', 422, ['format' => $format]);
    }

    public static function unknownTask(string $type): self
    {
        return new self('unknown_task_type', 422, ['type' => $type]);
    }

    public static function notReady(): self
    {
        return new self('task_not_ready', 409);
    }

    public static function artifactGone(): self
    {
        return new self('artifact_gone', 410);
    }

    public function render(): JsonResponse
    {
        return response()->json([
            'type' => 'about:blank',
            'title' => (string) __('scalability.errors.title'),
            'status' => $this->status,
            'detail' => $this->getMessage(),
            'code' => $this->errorKey,
        ], $this->status, array_filter([
            'Content-Type' => 'application/problem+json',
            'Retry-After' => $this->retryAfter !== null ? (string) $this->retryAfter : null,
        ]));
    }
}
