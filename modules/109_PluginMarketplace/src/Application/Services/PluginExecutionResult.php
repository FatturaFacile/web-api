<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

/**
 * Outcome of a sandboxed execution. The caller (the core) only ever receives this value: a plugin failure never becomes an exception of the core.
 */
final readonly class PluginExecutionResult
{
    private function __construct(
        public string $pluginId,
        public bool $success,
        public bool $skipped,
        public mixed $value,
        public ?string $error,
        public int $durationMs,
    ) {}

    public static function succeeded(string $pluginId, mixed $value, int $durationMs): self
    {
        return new self($pluginId, true, false, $value, null, $durationMs);
    }

    public static function failed(string $pluginId, string $error, int $durationMs): self
    {
        return new self($pluginId, false, false, null, $error, $durationMs);
    }

    /** Not run: the plugin is disabled or its circuit is open. Not audited, not counted. */
    public static function skipped(string $pluginId, string $reason): self
    {
        return new self($pluginId, false, true, null, $reason, 0);
    }
}
