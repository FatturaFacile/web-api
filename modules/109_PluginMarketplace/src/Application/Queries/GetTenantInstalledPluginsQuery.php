<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Queries;

/**
 * The plugins installed by the active company with their health and masked settings.
 */
final readonly class GetTenantInstalledPluginsQuery
{
    public function __construct(public ?string $installedId = null) {}
}
