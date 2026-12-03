<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * The answer of the ERP Copilot to a chat question.
 */
final readonly class CopilotAnswer
{
    /**
     * @param  list<array{label: string, url: string|null}>  $citations
     */
    public function __construct(
        public bool $ok,
        public string $markdown,
        public array $citations = [],
    ) {}
}
