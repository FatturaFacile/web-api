<?php

declare(strict_types=1);

use Database\Seeders\Translations\PluginMarketplaceFrontendTranslations;
use Modules\PluginMarketplace\Domain\Enums\PluginCategory;
use Modules\PluginMarketplace\Domain\Enums\PluginExtensionPoint;
use Modules\PluginMarketplace\Domain\Enums\PluginHook;
use Modules\PluginMarketplace\Domain\Enums\PluginPermission;
use Modules\PluginMarketplace\Domain\Enums\PluginRisk;
use Modules\PluginMarketplace\Domain\Enums\PluginUiSlot;

const PLG_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text exists in the four languages', function (): void {
    foreach (PluginMarketplaceFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' in '.PLG_LOCALES[$index]);
        }
    }
});

test('the placeholders are the same in every language', function (): void {
    foreach (PluginMarketplaceFrontendTranslations::definitions() as $key => $tuple) {
        $reference = null;

        foreach ($tuple as $text) {
            preg_match_all('/\{[a-z_]+\}|:attribute/', $text, $found);
            $names = $found[0];
            sort($names);
            $reference ??= $names;

            expect($names)->toBe($reference, $key);
        }
    }
});

test('the keys use the plugin namespaces and all() serves each language', function (): void {
    foreach (array_keys(PluginMarketplaceFrontendTranslations::definitions()) as $key) {
        expect($key)->toMatch('/^(PLUGINS\.[A-Z_]+\.[A-Za-z0-9_]+|NAV\.PLUGINS(_[A-Z]+)?|PAGE_TITLE\.PLUGINS_[A-Z]+)$/');
    }

    foreach (PLG_LOCALES as $locale) {
        expect(PluginMarketplaceFrontendTranslations::all($locale))->toHaveCount(count(PluginMarketplaceFrontendTranslations::definitions()));
    }

    expect(PluginMarketplaceFrontendTranslations::all('it')['PLUGINS.MSG.installed'])->toBe('Plugin installato.')
        ->and(PluginMarketplaceFrontendTranslations::all('de')['PLUGINS.HEALTH.state_OPEN'])->toBe('Ausgelöst')
        ->and(fn () => PluginMarketplaceFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('every permission, risk, category, hook, slot and extension point has its label', function (): void {
    $keys = array_keys(PluginMarketplaceFrontendTranslations::definitions());
    $expected = [];

    foreach (PluginPermission::cases() as $permission) {
        $expected[] = 'PLUGINS.PERM.'.$permission->value;
        $expected[] = 'PLUGINS.PERM_DESC.'.$permission->value;
    }

    foreach (PluginRisk::cases() as $risk) {
        $expected[] = 'PLUGINS.RISK.'.$risk->value;
    }

    foreach (PluginCategory::cases() as $category) {
        $expected[] = 'PLUGINS.CATEGORY.'.$category->value;
    }

    foreach (PluginHook::cases() as $hook) {
        $expected[] = 'PLUGINS.HOOK.'.str_replace('.', '_', $hook->value);
    }

    foreach (PluginUiSlot::cases() as $slot) {
        $expected[] = 'PLUGINS.SLOT_NAME.'.str_replace('.', '_', $slot->value);
    }

    foreach (PluginExtensionPoint::cases() as $point) {
        $expected[] = 'PLUGINS.EXT.'.$point->value;
    }

    expect(array_values(array_diff($expected, $keys)))->toBe([]);
});

test('every domain error code of the module has its text', function (): void {
    $keys = array_keys(PluginMarketplaceFrontendTranslations::definitions());
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/109_PluginMarketplace/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if ($file->getExtension() === 'php') {
            preg_match_all("/PluginDomainException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $found);
            $codes = [...$codes, ...$found[1]];
        }
    }

    $codes = array_values(array_unique($codes));

    expect($codes)->not->toBeEmpty();

    foreach ($codes as $code) {
        expect($keys)->toContain('PLUGINS.ERR.'.$code);
    }
});
