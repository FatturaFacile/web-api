<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Queries;

/**
 * One catalog plugin with its manifest, README and the installation state of the active company.
 */
final readonly class GetMarketplacePluginQuery
{
    public function __construct(public string $pluginId) {}
}
