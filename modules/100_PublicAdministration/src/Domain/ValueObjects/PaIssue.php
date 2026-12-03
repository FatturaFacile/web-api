<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\ValueObjects;

/**
 * A blocking rule broken by a public administration document: the code (its text lives in the translation seeders, key PA.ERR.<code>), the field it
 * belongs to (so the form highlights it) and the number of the line (1-based) when it is a line rule.
 */
final readonly class PaIssue
{
    /**
     * @param  array<string, string>  $params  values for the placeholders of the text
     */
    public function __construct(
        public string $code,
        public string $field,
        public ?int $line = null,
        public array $params = [],
    ) {}

    /**
     * @return array{code: string, field: string, line: int|null, params: array<string, string>}
     */
    public function toArray(): array
    {
        return ['code' => $this->code, 'field' => $this->field, 'line' => $this->line, 'params' => $this->params];
    }
}
