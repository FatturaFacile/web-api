<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Services;

use LogicException;

/**
 * The map between the placeholders sent to a cloud model and the values they stand for. It lives for the duration of one request
 * in memory: it cannot be serialised, and a dump shows the counts only, so it never reaches a log, a cache or a queue payload.
 */
final class PiiRedactionVault
{
    /** @var array<string, string> placeholder => original value */
    private array $originals = [];

    /** @var array<string, string> type|original value => placeholder */
    private array $placeholders = [];

    /** @var array<string, int> type => last sequence number */
    private array $sequences = [];

    private int $occurrences = 0;

    /**
     * The placeholder of a value: the same value of the same type always gets the same one, so the model can still tell that two
     * mentions are the same person.
     */
    public function tokenFor(string $type, string $value): string
    {
        $key = $type.'|'.$value;

        if (! isset($this->placeholders[$key])) {
            $this->sequences[$type] = ($this->sequences[$type] ?? 0) + 1;
            $placeholder = sprintf('[%s_%02d]', $type, $this->sequences[$type]);
            $this->placeholders[$key] = $placeholder;
            $this->originals[$placeholder] = $value;
        }

        $this->occurrences++;

        return $this->placeholders[$key];
    }

    public function original(string $placeholder): ?string
    {
        return $this->originals[strtoupper($placeholder)] ?? null;
    }

    /**
     * Number of replacements made (a value mentioned three times counts three).
     */
    public function redactedCount(): int
    {
        return $this->occurrences;
    }

    public function isEmpty(): bool
    {
        return $this->originals === [];
    }

    /**
     * @return array<string, mixed>
     */
    public function __debugInfo(): array
    {
        return ['entities' => count($this->originals), 'occurrences' => $this->occurrences];
    }

    /**
     * @return array<string, mixed>
     */
    public function __serialize(): array
    {
        throw new LogicException('The PII redaction vault is request scoped and is never serialised.');
    }
}
