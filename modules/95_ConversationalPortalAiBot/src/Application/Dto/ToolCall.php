<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Dto;

/**
 * A tool invocation requested by the model. The arguments are untrusted: the sandbox strips every scope argument before the tool runs.
 */
final readonly class ToolCall
{
    /**
     * @param  array<string, mixed>  $arguments
     */
    public function __construct(public string $name, public array $arguments = []) {}
}
