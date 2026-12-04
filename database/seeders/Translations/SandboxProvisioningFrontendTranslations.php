<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * The only UI string of the sandbox administration (Mod 105) that the menu of the SPA translates itself: the sidebar entry. Every other text of the demo and
 * sandbox screens is a row of demo_ui_contents served by the API (DemoUiContentCatalog). Each entry is [it, en, de, fr].
 */
final class SandboxProvisioningFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.SANDBOX_ADMIN' => ['Sandbox di collaudo', 'Staging sandboxes', 'Test-Sandboxes', 'Sandbox de test'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}
