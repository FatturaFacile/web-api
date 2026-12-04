<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

/**
 * Resets to the system default: a single key (one locale or all), a whole module scope, or every override of the tenant.
 * One of $keys, $moduleScope or $all must be given.
 */
final readonly class DeleteTenantTranslationOverrideCommand
{
    /**
     * @param  list<string>|null  $keys
     * @param  list<string>|null  $localeCodes  null: every locale
     */
    public function __construct(
        public string $tenantId,
        public ?array $keys = null,
        public ?array $localeCodes = null,
        public ?string $moduleScope = null,
        public bool $all = false,
    ) {}
}
