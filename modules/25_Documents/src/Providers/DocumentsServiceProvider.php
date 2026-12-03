<?php

declare(strict_types=1);

namespace Modules\Documents\Providers;

use Enterprise\AiGateway\Contracts\TenantAiConsentInterface;
use Illuminate\Contracts\Foundation\Application;
use Illuminate\Filesystem\FilesystemAdapter;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\ServiceProvider;
use League\Flysystem\Filesystem;
use Modules\Documents\Engines\GoogleVisionOcrEngine;
use Modules\Documents\Engines\PlainTextOcrEngine;
use Modules\Documents\Engines\TesseractOcrEngine;
use Modules\Documents\Services\OcrEngineRegistry;
use Modules\Documents\Services\TenantAiConsent;
use Modules\Documents\Vault\EncryptingFilesystemAdapter;
use Modules\Documents\Vault\VaultKey;

/**
 * Registers the routes and bindings of the Documents module.
 */
final class DocumentsServiceProvider extends ServiceProvider
{
    /**
     * Register the module bindings.
     */
    public function register(): void
    {
        $this->app->singleton(TenantAiConsentInterface::class, TenantAiConsent::class);

        // OCR engines in order of preference: the configured driver first, the other recogniser as its fallback, and the
        // built-in text engine (no recognition needed) last. An installation can tag more engines `dms.ocr_engines`.
        $this->app->tag($this->ocrEngineClasses(), 'dms.ocr_engines');
        $this->app->bind(OcrEngineRegistry::class, fn ($app): OcrEngineRegistry => new OcrEngineRegistry($app->tagged('dms.ocr_engines')));
    }

    /**
     * Bootstrap the module.
     */
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Storage::extend('dms-vault', function (Application $app, array $config): FilesystemAdapter {
            $innerName = (string) (config('dms.vault.inner_disk') ?: config('filesystems.private_disk', config('filesystems.default', 'local')));
            $inner = Storage::disk($innerName);

            if (! (bool) config('dms.vault.encrypt', true)) {
                return $inner;
            }

            $adapter = new EncryptingFilesystemAdapter($inner->getAdapter(), VaultKey::master());

            return new FilesystemAdapter(new Filesystem($adapter, $config), $adapter, $config);
        });
    }

    /**
     * @return list<class-string>
     */
    private function ocrEngineClasses(): array
    {
        $engines = config('dms.ocr.driver') === 'google_vision'
            ? [GoogleVisionOcrEngine::class, TesseractOcrEngine::class]
            : [TesseractOcrEngine::class, GoogleVisionOcrEngine::class];

        return [...$engines, PlainTextOcrEngine::class];
    }
}
