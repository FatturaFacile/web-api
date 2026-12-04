<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\ValueObjects;

use Modules\ConversationalPortalAiBot\Domain\Enums\GuardrailStatus;

/**
 * Verdict of the deterministic fact guardrail: the text to show (corrected when needed) and what was found.
 */
final readonly class GuardrailResult
{
    /**
     * @param  list<array{type: string, found: string, expected: string|null}>  $notes
     */
    public function __construct(public GuardrailStatus $status, public string $text, public array $notes = []) {}

    public function isBlocked(): bool
    {
        return $this->status === GuardrailStatus::Blocked;
    }
}
