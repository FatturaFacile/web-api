<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\FiscalProtectionRules;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\Cache;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;

/**
 * Stamps the fiscal protection (HARD_BLOCK / WARN_UI_ONLY) on the legally mandatory texts of the system dictionary: Swiss QR-Bill, LIVA /
 * MWST, FatturaPA SDI "Natura" codes and the DPR 633/72 notices (i18n customizer, Mod 131, issue #377). Idempotent; also run at the end of
 * {@see FrontendTranslationSeeder}, which replaces the dictionary rows.
 */
final class FiscalProtectedKeysSeeder extends Seeder
{
    public function run(): void
    {
        FiscalProtectionRules::apply();

        Cache::forget('translations_global_it');
        app(DictionaryCache::class)->flushSystem();
    }
}
