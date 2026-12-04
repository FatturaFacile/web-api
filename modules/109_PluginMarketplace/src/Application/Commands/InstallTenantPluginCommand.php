<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Commands;

/**
 * Install a catalog plugin for the active company, with the consent of the administrator to the scopes and outbound hosts it requests.
 */
final readonly class InstallTenantPluginCommand
{
    /**
     * @param  list<string>  $acceptedPermissions
     * @param  list<string>  $acceptedDomains
     * @param  array<string, mixed>  $settings
     */
    public function __construct(
        public string $pluginId,
        public ?string $userId,
        public array $acceptedPermissions,
        public array $acceptedDomains,
        public array $settings = [],
    ) {}
}
