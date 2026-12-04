<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\DTOs;

use Modules\AiGovernance\Domain\Enums\HitlStatus;

/**
 * The answer of the gateway: the text (placeholders restored when the user may see them), what it cost and whether a human has to approve it
 * before it changes accounting, tax or HR data.
 */
final readonly class AiExecutionResponse
{
    /**
     * @param  array<string, mixed>  $route
     */
    public function __construct(
        public string $content,
        public string $auditLogId,
        public string $correlationId,
        public array $route,
        public int $inputTokens,
        public int $outputTokens,
        public int $piiEntitiesDetected,
        public bool $rehydrated,
        public bool $requiresHitl,
        public HitlStatus $hitlStatus,
        public int $latencyMs,
    ) {}

    /**
     * A mutation that follows this answer may only run when no review is pending or rejected.
     */
    public function mayMutate(): bool
    {
        return ! $this->requiresHitl;
    }
}
