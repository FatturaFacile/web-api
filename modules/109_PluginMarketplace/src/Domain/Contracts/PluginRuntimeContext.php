<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

use Modules\PluginMarketplace\Domain\Enums\PluginPermission;

/**
 * What the sandbox hands to a plugin handler: the company, the plugin, its decrypted settings, the sandboxed HTTP client and the time left.
 */
interface PluginRuntimeContext
{
    public function tenantId(): string;

    public function pluginId(): string;

    /**
     * @return array<string, mixed>
     */
    public function settings(): array;

    public function http(): PluginHttpClient;

    public function hasPermission(PluginPermission $permission): bool;

    public function remainingMilliseconds(): int;
}
