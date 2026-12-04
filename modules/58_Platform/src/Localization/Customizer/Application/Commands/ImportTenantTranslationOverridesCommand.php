<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

/**
 * Imports a file of overrides (JSON, XLIFF, CSV). With `dryRun` nothing is written and the preview is returned.
 */
final readonly class ImportTenantTranslationOverridesCommand
{
    /**
     * @param  list<array{locale_code: string, resource_key: string, value: string}>  $rows
     */
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public array $rows,
        public bool $dryRun = true,
        public bool $acknowledgeFiscalWarning = false,
        public bool $strict = false,
    ) {}
}
