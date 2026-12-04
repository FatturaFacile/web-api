<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Providers;

use App\Models\User;
use Illuminate\Support\Facades\Broadcast;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\ServiceProvider;
use Modules\Platform\Localization\Customizer\Domain\Contracts\ITranslationProtectionStrategy;
use Modules\Platform\Localization\Customizer\Domain\Events\TenantTranslationUpdatedDomainEvent;
use Modules\Platform\Localization\Customizer\Infrastructure\Broadcast\BroadcastTenantTranslationUpdate;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\FiscalProtectedKeysStrategy;
use Modules\Platform\Localization\Domain\Contracts\TranslationCatalogRepository;
use Modules\Platform\Localization\Domain\Contracts\TranslationLookup;
use Modules\Platform\Localization\Domain\Events\LocaleSettingsChanged;
use Modules\Platform\Localization\Domain\Events\TranslationsChanged;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;
use Modules\Platform\Localization\Infrastructure\Console\CheckMissingTranslationsCommand;
use Modules\Platform\Localization\Infrastructure\Listeners\FlushDictionaryCache;
use Modules\Platform\Localization\Infrastructure\Persistence\DatabaseTranslationRepository;

/**
 * Localization and i18n engine of the platform: versioned dictionaries, translation overrides per tenant, regional
 * formatting, fiscal localization, master data translations and the `i18n:check-missing` CI gate. The i18n customizer
 * (Mod 131) adds the vertical terminology presets, the fiscal protection of statutory texts, the delta-sync bundles and the
 * live channel `tenant.{tenantId}.translations`.
 */
final class LocalizationServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(DictionaryCache::class);
        $this->app->singleton(DatabaseTranslationRepository::class);
        $this->app->bind(TranslationCatalogRepository::class, DatabaseTranslationRepository::class);
        $this->app->bind(TranslationLookup::class, DatabaseTranslationRepository::class);
        $this->app->bind(ITranslationProtectionStrategy::class, FiscalProtectedKeysStrategy::class);
    }

    public function boot(): void
    {
        $this->app->booted(function (): void {
            $this->loadRoutesFrom(__DIR__.'/../../../routes/localization.php');
            $this->loadRoutesFrom(__DIR__.'/../../../routes/i18n_customizer.php');
        });

        Event::listen([TranslationsChanged::class, LocaleSettingsChanged::class], [FlushDictionaryCache::class, 'handle']);
        Event::listen(TenantTranslationUpdatedDomainEvent::class, [BroadcastTenantTranslationUpdate::class, 'handle']);

        // Every member of the company listens to its translations; only members are authorised on the private channel.
        Broadcast::channel('tenant.{tenantId}.translations', static fn (User $user, string $tenantId): bool => $user->belongsToTenant($tenantId));

        if ($this->app->runningInConsole()) {
            $this->commands([CheckMissingTranslationsCommand::class]);
        }
    }
}
