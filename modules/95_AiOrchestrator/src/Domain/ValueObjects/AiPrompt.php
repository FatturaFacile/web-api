<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

/**
 * What a module sends to a model. `entities` are the names and addresses the module knows to be personal (a customer, a supplier,
 * a street): the guardrail replaces them in the text next to the identifiers it finds by pattern.
 */
final readonly class AiPrompt
{
    /**
     * @param  list<array{role: string, content: string}>  $history  earlier turns, role "user" or "assistant"
     * @param  list<AiImage>  $images
     * @param  list<array{type: string, value: string}>  $entities  type PERSON, COMPANY or ADDRESS
     */
    public function __construct(
        public string $userPrompt,
        public ?string $system = null,
        public array $history = [],
        public array $images = [],
        public float $temperature = 0.2,
        public ?int $maxOutputTokens = null,
        public array $entities = [],
    ) {}

    public function with(string $userPrompt, ?string $system, array $history): self
    {
        return new self($userPrompt, $system, $history, $this->images, $this->temperature, $this->maxOutputTokens, $this->entities);
    }
}
