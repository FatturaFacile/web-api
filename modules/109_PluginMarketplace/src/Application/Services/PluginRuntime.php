<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Modules\PluginMarketplace\Domain\Contracts\PluginHttpClient;
use Modules\PluginMarketplace\Domain\Contracts\PluginRuntimeContext;
use Modules\PluginMarketplace\Domain\Enums\PluginPermission;

/**
 * Runtime context of one sandboxed execution. The time budget is a deadline (microtime): handlers and the HTTP client read what is left.
 */
final class PluginRuntime implements PluginRuntimeContext
{
    /**
     * @param  array<string, mixed>  $settings
     * @param  list<string>  $permissions
     */
    public function __construct(
        private readonly string $tenantId,
        private readonly string $pluginId,
        private readonly array $settings,
        private readonly array $permissions,
        private readonly PluginHttpClient $http,
        private readonly float $deadline,
    ) {}

    public function tenantId(): string
    {
        return $this->tenantId;
    }

    public function pluginId(): string
    {
        return $this->pluginId;
    }

    public function settings(): array
    {
        return $this->settings;
    }

    public function http(): PluginHttpClient
    {
        return $this->http;
    }

    public function hasPermission(PluginPermission $permission): bool
    {
        return in_array($permission->value, $this->permissions, true);
    }

    public function remainingMilliseconds(): int
    {
        return max(0, (int) floor(($this->deadline - microtime(true)) * 1000));
    }
}
