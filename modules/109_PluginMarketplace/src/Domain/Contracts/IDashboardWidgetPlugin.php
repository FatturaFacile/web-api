<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Contracts;

/**
 * Extension point: declarative widgets of a UI slot. A widget is data, never markup or script:
 * `{id, type: kpi|table|text, title_key, value?, unit?, columns?, rows?, text_key?}`; the keys are plugin localization keys.
 */
interface IDashboardWidgetPlugin
{
    /**
     * @return list<array<string, mixed>>
     */
    public function widgets(PluginRuntimeContext $context, string $slot): array;
}
