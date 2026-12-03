<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Commands;

/**
 * Replace the settings of an installed plugin (validated against its configuration schema, encrypted at rest).
 */
final readonly class ConfigurePluginSettingsCommand
{
    /**
     * @param  array<string, mixed>  $settings
     */
    public function __construct(public string $installedId, public array $settings) {}
}
