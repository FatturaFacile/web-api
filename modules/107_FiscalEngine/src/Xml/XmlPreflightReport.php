<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml;

/**
 * Outcome of a preventive schema check.
 */
final readonly class XmlPreflightReport
{
    /**
     * @param  list<string>  $errors
     */
    public function __construct(
        public string $schema,
        public string $version,
        public bool $checked,
        public array $errors,
    ) {}

    public function valid(): bool
    {
        return $this->errors === [];
    }

    /**
     * @return array{schema: string, version: string, checked: bool, valid: bool, errors: list<string>}
     */
    public function toArray(): array
    {
        return ['schema' => $this->schema, 'version' => $this->version, 'checked' => $this->checked, 'valid' => $this->valid(), 'errors' => $this->errors];
    }
}
