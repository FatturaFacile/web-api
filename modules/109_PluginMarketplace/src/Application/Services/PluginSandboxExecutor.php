<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Closure;
use Illuminate\Support\Facades\DB;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;
use Modules\PluginMarketplace\Domain\Repositories\PluginExecutionAuditRepository;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;
use Throwable;

/**
 * Runs plugin code so that it can never hurt the core. Disabled plugins and plugins whose circuit is open are skipped. Everything else runs inside a savepoint
 * (a failed plugin rolls back its own writes only), under a time budget (the handler and the HTTP client read the deadline, an overrun is a failure and its
 * result is discarded) and with the sandboxed HTTP client. Every exception, timeout or violation is caught, written to the execution audit and counted by the
 * circuit breaker; the caller gets a PluginExecutionResult and the core transaction continues. Audit and breaker errors are reported, never thrown.
 */
final class PluginSandboxExecutor
{
    public function __construct(
        private readonly PluginHandlerRegistry $handlers,
        private readonly PluginCircuitBreaker $breaker,
        private readonly PluginExecutionAuditRepository $audit,
        private readonly int $timeoutMilliseconds,
    ) {}

    public function timeoutMilliseconds(): int
    {
        return $this->timeoutMilliseconds;
    }

    /**
     * @param  Closure(object, PluginRuntime): mixed  $invoke  receives the resolved handler and the runtime context
     */
    public function execute(
        TenantInstalledPlugin $installed,
        MarketplacePluginManifest $manifest,
        string $handlerKey,
        string $hook,
        Closure $invoke,
        ?string $extensionPoint = null,
    ): PluginExecutionResult {
        $pluginId = $installed->plugin_id;

        if (! $installed->is_enabled) {
            return PluginExecutionResult::skipped($pluginId, 'disabled');
        }

        if (! $this->safely(fn (): bool => $this->breaker->isAvailable($installed), true)) {
            return PluginExecutionResult::skipped($pluginId, 'circuit_open');
        }

        $this->safely(function () use ($installed): void {
            $this->breaker->beforeCall($installed);
        });

        $started = microtime(true);
        $runtime = $this->runtime($installed, $manifest, $started);

        try {
            $value = DB::transaction(fn (): mixed => $invoke($this->handlers->resolve($pluginId, $handlerKey), $runtime));

            if ($runtime->remainingMilliseconds() <= 0) {
                throw PluginSandboxViolation::because('timeout', 'The plugin exceeded the time budget of '.$this->timeoutMilliseconds.' ms.');
            }
        } catch (Throwable $error) {
            $duration = $this->elapsed($started);
            $message = $error instanceof PluginSandboxViolation ? '['.$error->violation().'] '.$error->getMessage() : $error::class.': '.$error->getMessage();
            $this->recordOutcome($installed, $hook, $extensionPoint, $duration, false, $message);

            return PluginExecutionResult::failed($pluginId, $message, $duration);
        }

        $duration = $this->elapsed($started);
        $this->recordOutcome($installed, $hook, $extensionPoint, $duration, true, null);

        return PluginExecutionResult::succeeded($pluginId, $value, $duration);
    }

    private function runtime(TenantInstalledPlugin $installed, MarketplacePluginManifest $manifest, float $started): PluginRuntime
    {
        $deadline = $started + $this->timeoutMilliseconds / 1000;
        $permissions = $manifest->required_permissions;
        $granted = array_values(array_intersect($permissions, $installed->granted_permissions ?? $permissions));

        $http = new SandboxedHttpClient(
            $manifest->allowed_outbound_domains,
            in_array('OutboundHttpDomains', $granted, true),
            static fn (): int => max(0, (int) floor(($deadline - microtime(true)) * 1000)),
        );

        return new PluginRuntime((string) $installed->tenant_id, $installed->plugin_id, $installed->encrypted_settings_json ?? [], $granted, $http, $deadline);
    }

    private function recordOutcome(TenantInstalledPlugin $installed, string $hook, ?string $extensionPoint, int $duration, bool $success, ?string $error): void
    {
        $this->safely(function () use ($installed, $hook, $extensionPoint, $duration, $success, $error): void {
            $this->audit->record((string) $installed->tenant_id, $installed->plugin_id, $hook, $extensionPoint, $duration, $success, $error);
        });
        $this->safely(function () use ($installed, $success): void {
            $success ? $this->breaker->recordSuccess($installed) : $this->breaker->recordFailure($installed);
        });
    }

    private function elapsed(float $started): int
    {
        return (int) round((microtime(true) - $started) * 1000);
    }

    /**
     * @template T
     *
     * @param  Closure(): T  $work
     * @param  T|null  $fallback
     * @return T|null
     */
    private function safely(Closure $work, mixed $fallback = null): mixed
    {
        try {
            return $work();
        } catch (Throwable $error) {
            report($error);

            return $fallback;
        }
    }
}
