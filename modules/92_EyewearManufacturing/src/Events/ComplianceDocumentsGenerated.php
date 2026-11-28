<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Events;

/**
 * A declaration of conformity with its UDI labels was generated.
 */
final readonly class ComplianceDocumentsGenerated
{
    public function __construct(
        public string $recordId,
        public string $declarationNumber,
        public string $framework,
    ) {}
}
