<?php

declare(strict_types=1);

use Illuminate\Filesystem\Filesystem;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PluginMarketplace\Domain\Services\PluginConfigSchemaValidator;
use Modules\PluginMarketplace\Domain\Services\PluginManifestValidator;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->scaffoldRoot = sys_get_temp_dir().DIRECTORY_SEPARATOR.'plugin-scaffold-'.bin2hex(random_bytes(4));
});

afterEach(function (): void {
    (new Filesystem)->deleteDirectory($this->scaffoldRoot);
});

test('plugin:create generates the complete starter package', function (): void {
    $this->artisan('plugin:create', ['name' => 'postfinance-ebill', '--vendor' => 'ch.example', '--path' => $this->scaffoldRoot])->assertSuccessful();

    $root = $this->scaffoldRoot.DIRECTORY_SEPARATOR.'ch.example.postfinance-ebill';

    foreach (['plugin.json', 'README.md', 'src/DashboardWidget.php', 'src/InvoiceIssuedHandler.php', 'migrations/001_create_notes.json', 'tests/DashboardWidgetTest.php',
        'localization/it-CH.json', 'localization/de-CH.json', 'localization/fr-CH.json', 'localization/en.json', 'localization/it-IT.json'] as $file) {
        expect(is_file($root.'/'.$file))->toBeTrue($file);
    }
});

test('the generated plugin.json is accepted by the marketplace validator', function (): void {
    $this->artisan('plugin:create', ['name' => 'swiss-qr-bill', '--path' => $this->scaffoldRoot, '--author' => 'Acme AG'])->assertSuccessful();

    $manifest = json_decode((string) file_get_contents($this->scaffoldRoot.'/com.example.swiss-qr-bill/plugin.json'), true, flags: JSON_THROW_ON_ERROR);

    expect((new PluginManifestValidator(new PluginConfigSchemaValidator))->errors($manifest))->toBe([])
        ->and($manifest['plugin_id'])->toBe('com.example.swiss-qr-bill')
        ->and($manifest['author'])->toBe('Acme AG')
        ->and($manifest['version'])->toBe('0.1.0')
        ->and(array_keys($manifest['entry_points']['localization']))->toBe(['it-CH', 'it-IT', 'de-CH', 'fr-CH', 'en'])
        ->and($manifest['entry_points']['migrations'][0]['operations'][0]['table'])->toStartWith(PluginIdentity::tablePrefix('com.example.swiss-qr-bill'));
});

test('the localization files hold the same keys in the five locales', function (): void {
    $this->artisan('plugin:create', ['name' => 'demo-plugin', '--path' => $this->scaffoldRoot])->assertSuccessful();

    $keys = [];

    foreach (['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'] as $locale) {
        $texts = json_decode((string) file_get_contents($this->scaffoldRoot.'/com.example.demo-plugin/localization/'.$locale.'.json'), true, flags: JSON_THROW_ON_ERROR);
        $keys[$locale] = array_keys($texts);

        expect(array_filter($texts, fn (string $text): bool => trim($text) === ''))->toBe([]);
    }

    expect(array_unique(array_map('json_encode', $keys)))->toHaveCount(1);
});

test('the generated PHP files are valid and implement the typed contracts', function (): void {
    $this->artisan('plugin:create', ['name' => 'typed-demo', '--path' => $this->scaffoldRoot])->assertSuccessful();
    $root = $this->scaffoldRoot.'/com.example.typed-demo';

    foreach (['src/DashboardWidget.php', 'src/InvoiceIssuedHandler.php', 'tests/DashboardWidgetTest.php'] as $file) {
        $source = (string) file_get_contents($root.'/'.$file);

        expect($source)->toStartWith("<?php\n\ndeclare(strict_types=1);")->and(token_get_all($source, TOKEN_PARSE))->not->toBeEmpty();
    }

    expect(file_get_contents($root.'/src/DashboardWidget.php'))->toContain('implements IDashboardWidgetPlugin')->toContain('namespace Plugins\ComExampleTypedDemo;')
        ->and(file_get_contents($root.'/src/InvoiceIssuedHandler.php'))->toContain('implements PluginHookHandler')
        ->and(file_get_contents($root.'/tests/DashboardWidgetTest.php'))->toContain('namespace Plugins\ComExampleTypedDemo\Tests;')->toContain('use Plugins\ComExampleTypedDemo\DashboardWidget;');
});

test('a full reverse-DNS name is used as it is', function (): void {
    $this->artisan('plugin:create', ['name' => 'ch.fatturafacile.custom-widget', '--path' => $this->scaffoldRoot])->assertSuccessful();

    expect(is_file($this->scaffoldRoot.'/ch.fatturafacile.custom-widget/plugin.json'))->toBeTrue();
});

test('an existing package is protected unless --force is given', function (): void {
    $this->artisan('plugin:create', ['name' => 'protected-one', '--path' => $this->scaffoldRoot])->assertSuccessful();
    $manifest = $this->scaffoldRoot.'/com.example.protected-one/plugin.json';
    file_put_contents($manifest, 'edited by the developer');

    $this->artisan('plugin:create', ['name' => 'protected-one', '--path' => $this->scaffoldRoot])->assertFailed();
    expect(file_get_contents($manifest))->toBe('edited by the developer');

    $this->artisan('plugin:create', ['name' => 'protected-one', '--path' => $this->scaffoldRoot, '--force' => true])->assertSuccessful();
    expect(file_get_contents($manifest))->toContain('"plugin_id": "com.example.protected-one"');
});

test('an invalid plugin name is refused and nothing is written', function (): void {
    $this->artisan('plugin:create', ['name' => '!!!', '--path' => $this->scaffoldRoot])->assertFailed();

    expect(is_dir($this->scaffoldRoot))->toBeFalse();
});
