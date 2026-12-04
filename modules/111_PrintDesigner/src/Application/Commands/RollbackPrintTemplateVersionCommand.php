<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Commands;

/**
 * Restores the layout and print styles of a historical version as a new version.
 */
final readonly class RollbackPrintTemplateVersionCommand
{
    public function __construct(
        public string $templateId,
        public int $versionNumber,
        public ?string $changeSummary = null,
        public ?string $userId = null,
    ) {}
}
