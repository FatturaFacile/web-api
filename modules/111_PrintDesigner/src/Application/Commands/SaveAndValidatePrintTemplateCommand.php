<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Commands;

use Modules\PrintDesigner\Application\Support\TemplateDraft;

/**
 * Validates a template (layout schema, binding and expression whitelist, compliance strategies) and stores it as a new version.
 */
final readonly class SaveAndValidatePrintTemplateCommand
{
    public function __construct(
        public ?string $templateId,
        public TemplateDraft $draft,
        public ?string $userId = null,
    ) {}
}
