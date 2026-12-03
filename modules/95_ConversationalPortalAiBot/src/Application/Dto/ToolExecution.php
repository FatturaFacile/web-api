<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Dto;

use Modules\ConversationalPortalAiBot\Domain\Enums\ToolOutcome;

/**
 * Outcome of one sandboxed tool call: the audited verdict and, only when the tool ran, what it read.
 */
final readonly class ToolExecution
{
    public function __construct(public ToolCall $call, public ToolOutcome $outcome, public ?ToolResult $result = null, public ?string $error = null) {}

    public function succeeded(): bool
    {
        return $this->outcome === ToolOutcome::Executed && $this->result !== null;
    }
}
