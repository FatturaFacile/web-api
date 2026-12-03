<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Modules\PluginMarketplace\Domain\Contracts\IDashboardWidgetPlugin;
use Modules\PluginMarketplace\Domain\Enums\PluginUiSlot;
use Modules\PluginMarketplace\Domain\Exceptions\PluginSandboxViolation;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;

/**
 * Collects the declarative widgets of the plugins that declared a UI slot. Each plugin runs in the sandbox and its answer is reduced to a whitelisted shape
 * (kpi, table, text; localization keys, scalar values, bounded sizes): a plugin can never inject markup or script into the web client, and one that fails
 * simply contributes an `unavailable` entry that the slot outlet shows inside its error boundary.
 */
final class PluginSlotService
{
    private const string KEY = '/^[a-z0-9_.]{1,80}$/';

    private const array TYPES = ['kpi', 'table', 'text'];

    public function __construct(
        private readonly TenantInstalledPluginRepository $installed,
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly PluginSandboxExecutor $executor,
    ) {}

    /**
     * @return list<array{plugin_id: string, i18n_prefix: string, name: string, available: bool, widgets: list<array<string, mixed>>}>
     */
    public function collect(PluginUiSlot $slot): array
    {
        $entries = [];

        foreach ($this->installed->enabled() as $installed) {
            $manifest = $this->catalog->findByPluginId($installed->plugin_id);

            if ($manifest === null) {
                continue;
            }

            foreach ((array) ($manifest->entry_points_json['ui_slots'] ?? []) as $declared) {
                if (! is_array($declared) || ($declared['slot'] ?? null) !== $slot->value || ! is_string($declared['handler'] ?? null)) {
                    continue;
                }

                $result = $this->executor->execute(
                    $installed,
                    $manifest,
                    $declared['handler'],
                    'slot.'.$slot->value,
                    static function (object $handler, PluginRuntime $runtime) use ($slot): array {
                        if (! $handler instanceof IDashboardWidgetPlugin) {
                            throw PluginSandboxViolation::because('contract_not_implemented', 'The handler does not implement '.IDashboardWidgetPlugin::class.'.');
                        }

                        return $handler->widgets($runtime, $slot->value);
                    },
                    'dashboard_widget',
                );

                if ($result->skipped) {
                    continue;
                }

                $entries[] = [
                    'plugin_id' => $installed->plugin_id,
                    'i18n_prefix' => PluginIdentity::translationPrefix($installed->plugin_id),
                    'name' => $manifest->name,
                    'available' => $result->success,
                    'widgets' => $result->success && is_array($result->value) ? $this->sanitize($result->value) : [],
                ];
            }
        }

        return $entries;
    }

    /**
     * @param  array<array-key, mixed>  $widgets
     * @return list<array<string, mixed>>
     */
    public function sanitize(array $widgets): array
    {
        $clean = [];

        foreach (array_slice($widgets, 0, 12) as $widget) {
            if (! is_array($widget) || ! in_array($widget['type'] ?? null, self::TYPES, true) || ! $this->key($widget['title_key'] ?? null)) {
                continue;
            }

            $base = ['id' => $this->id($widget['id'] ?? null), 'type' => $widget['type'], 'title_key' => $widget['title_key']];

            $clean[] = match ($widget['type']) {
                'kpi' => $base + ['value' => $this->scalar($widget['value'] ?? null), 'unit' => $this->scalar($widget['unit'] ?? null, 10)],
                'text' => $base + ['text_key' => $this->key($widget['text_key'] ?? null) ? $widget['text_key'] : null],
                default => $base + $this->table($widget),
            };
        }

        return $clean;
    }

    /**
     * @param  array<array-key, mixed>  $widget
     * @return array{columns: list<array{key: string, label_key: string}>, rows: list<array<string, string>>}
     */
    private function table(array $widget): array
    {
        $columns = [];

        foreach (array_slice((array) ($widget['columns'] ?? []), 0, 8) as $column) {
            if (is_array($column) && is_string($column['key'] ?? null) && preg_match('/^[a-z][a-z0-9_]{0,30}$/', $column['key']) === 1 && $this->key($column['label_key'] ?? null)) {
                $columns[] = ['key' => $column['key'], 'label_key' => (string) $column['label_key']];
            }
        }

        $keys = array_column($columns, 'key');
        $rows = [];

        foreach (array_slice((array) ($widget['rows'] ?? []), 0, 50) as $row) {
            if (! is_array($row)) {
                continue;
            }

            $cells = [];

            foreach ($keys as $key) {
                $cells[$key] = $this->scalar($row[$key] ?? null) ?? '';
            }

            $rows[] = $cells;
        }

        return ['columns' => $columns, 'rows' => $rows];
    }

    private function key(mixed $value): bool
    {
        return is_string($value) && preg_match(self::KEY, $value) === 1;
    }

    private function id(mixed $value): string
    {
        return is_string($value) && preg_match('/^[a-z0-9_-]{1,60}$/', $value) === 1 ? $value : 'widget';
    }

    private function scalar(mixed $value, int $max = 120): ?string
    {
        return is_scalar($value) ? mb_substr(strip_tags((string) $value), 0, $max) : null;
    }
}
