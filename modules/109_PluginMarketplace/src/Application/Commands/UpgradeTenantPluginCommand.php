<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Commands;

/**
 * Upgrade an installed plugin to the catalog version, with a new consent to its scopes and hosts; the stored settings are kept (new values are merged over them).
 */
final readonly class UpgradeTenantPluginCommand
{
    /**
     * @param  list<string>  $acceptedPermissions
     * @param  list<string>  $acceptedDomains
     * @param  array<string, mixed>  $settings
     */
    public function __construct(
        public string $installedId,
        public array $acceptedPermissions,
        public array $acceptedDomains,
        public bool $acceptBreaking = false,
        public array $settings = [],
    ) {}
}
