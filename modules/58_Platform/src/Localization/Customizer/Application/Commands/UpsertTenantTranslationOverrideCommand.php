<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

/**
 * Saves one or many overrides of a tenant, across one or several locales, in one transaction.
 */
final readonly class UpsertTenantTranslationOverrideCommand
{
    /**
     * @param  list<array{resource_key: string, locale_code: string, value: string}>  $overrides
     */
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public array $overrides,
        public bool $acknowledgeFiscalWarning = false,
        public string $source = 'manual',
    ) {}
}
