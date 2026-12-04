<?php

declare(strict_types=1);

use Database\Seeders\FiscalProtectedKeysSeeder;
use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\FiscalProtectionRules;
use Database\Seeders\Translations\I18nCustomizerFrontendTranslations;
use Database\Seeders\Translations\LocalizationStatutoryTranslations;
use Database\Seeders\TranslationSeeder;
use Database\Seeders\VerticalTerminologyPresetSeeder;
use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Domain\Enums\ProtectionMode;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\FiscalAcknowledgementRequiredException;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\FiscalProtectedTranslationException;
use Modules\Platform\Localization\Customizer\Domain\Services\IcuPlaceholderValidator;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\FiscalProtectedKeysStrategy;

require_once __DIR__.'/CustomizerSupport.php';

beforeEach(function (): void {
    locSetUp($this);
    custSeedDictionary();
    $this->strategy = new FiscalProtectedKeysStrategy;
});

it('leaves an ordinary key unprotected', function (): void {
    $decision = $this->strategy->decide('crm.title');

    expect($decision->isProtected())->toBeFalse()
        ->and($decision->mode)->toBeNull()
        ->and($this->strategy->assertCustomisable('crm.title', false)->isProtected())->toBeFalse();
});

it('blocks a statutory key (HARD_BLOCK) whatever the acknowledgement', function (): void {
    $decision = $this->strategy->decide('statutory.ch.vat_suffix');

    expect($decision->mode)->toBe(ProtectionMode::HardBlock)
        ->and($decision->blocks())->toBeTrue()
        ->and($decision->reasonKey)->toBe('I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY');

    expect(fn () => $this->strategy->assertCustomisable('statutory.ch.vat_suffix', false))->toThrow(FiscalProtectedTranslationException::class);
    expect(fn () => $this->strategy->assertCustomisable('statutory.ch.vat_suffix', true))->toThrow(FiscalProtectedTranslationException::class);
});

it('treats a locked row as HARD_BLOCK even without a protection mode', function (): void {
    locSystemText('en', 'legacy.locked', 'Locked', true);

    expect($this->strategy->decide('legacy.locked')->mode)->toBe(ProtectionMode::HardBlock)
        ->and($this->strategy->decide('legacy.locked')->reasonKey)->toBe(FiscalProtectedKeysStrategy::REASON_STATUTORY);
});

it('requires the acknowledgement for a fiscal label (WARN_UI_ONLY)', function (): void {
    $decision = $this->strategy->decide('gl.vat_label');

    expect($decision->mode)->toBe(ProtectionMode::WarnUiOnly)
        ->and($decision->needsAcknowledgement())->toBeTrue()
        ->and($decision->blocks())->toBeFalse()
        ->and($decision->mode->clientName())->toBe('WARN');

    expect(fn () => $this->strategy->assertCustomisable('gl.vat_label', false))->toThrow(FiscalAcknowledgementRequiredException::class);
    expect($this->strategy->assertCustomisable('gl.vat_label', true)->mode)->toBe(ProtectionMode::WarnUiOnly);
});

it('lets the strongest mode of any locale win', function (): void {
    locSystemText('en', 'mixed.label', 'Mixed');
    locSystemText('de', 'mixed.label', 'Gemischt');
    DB::table('translations')->whereNull('tenant_id')->where('key', 'mixed.label')->where('locale', 'en')->update(['protection_mode' => 'WARN_UI_ONLY']);
    DB::table('translations')->whereNull('tenant_id')->where('key', 'mixed.label')->where('locale', 'de')->update(['protection_mode' => 'HARD_BLOCK']);

    expect($this->strategy->decide('mixed.label')->mode)->toBe(ProtectionMode::HardBlock);
});

it('decides many keys at once and lists every protected key', function (): void {
    $decisions = $this->strategy->decideMany(['crm.title', 'gl.vat_label', 'statutory.ch.vat_suffix', 'crm.title']);

    expect(array_keys($decisions))->toBe(['crm.title', 'gl.vat_label', 'statutory.ch.vat_suffix'])
        ->and($decisions['crm.title']->isProtected())->toBeFalse()
        ->and($decisions['gl.vat_label']->needsAcknowledgement())->toBeTrue()
        ->and(array_keys($this->strategy->allProtected()))->toEqualCanonicalizing(['gl.vat_label', 'statutory.ch.vat_suffix']);
});

it('ignores the tenant rows when deciding', function (): void {
    locText($this->tenant->id, 'de', 'crm.title', 'Adressen');
    DB::table('translations')->where('tenant_id', $this->tenant->id)->update(['protection_mode' => 'HARD_BLOCK']);

    expect($this->strategy->decide('crm.title')->isProtected())->toBeFalse();
});

it('stamps the fiscal protection rules on the system dictionary and is idempotent', function (): void {
    foreach (['en', 'de'] as $locale) {
        foreach ([
            'statutory.ch.qr_bill.receipt' => 'Receipt',
            'statutory.it.natura.n4' => 'Exempt',
            'GL.VAT_MWST_BASIS' => 'MWST basis',
            'BREADCRUMB.SWISS_QR_BILL' => 'Swiss QR-Bill',
            'audit.actions.SDI_SENT' => 'Sent to SDI',
            'BREADCRUMB.CANALE_SDI' => 'SDI channel',
            'inventory.OLIVA_OIL' => 'Olive oil',
            'ordinary.title' => 'Ordinary',
        ] as $key => $value) {
            locSystemText($locale, $key, $value);
        }
    }

    expect(FiscalProtectionRules::apply())->toBeGreaterThan(0);

    $mode = fn (string $key): ?string => DB::table('translations')->whereNull('tenant_id')->where('key', $key)->value('protection_mode');

    expect($mode('statutory.ch.qr_bill.receipt'))->toBe('HARD_BLOCK')
        ->and($mode('statutory.it.natura.n4'))->toBe('HARD_BLOCK')
        ->and((bool) DB::table('translations')->whereNull('tenant_id')->where('key', 'statutory.ch.qr_bill.receipt')->value('is_locked'))->toBeTrue()
        ->and($mode('GL.VAT_MWST_BASIS'))->toBe('WARN_UI_ONLY')
        ->and($mode('BREADCRUMB.SWISS_QR_BILL'))->toBe('WARN_UI_ONLY')
        ->and($mode('audit.actions.SDI_SENT'))->toBe('WARN_UI_ONLY')
        ->and($mode('BREADCRUMB.CANALE_SDI'))->toBe('WARN_UI_ONLY')
        ->and($mode('inventory.OLIVA_OIL'))->toBeNull()
        ->and($mode('ordinary.title'))->toBeNull();

    expect(FiscalProtectionRules::apply())->toBe(0);

    (new FiscalProtectedKeysSeeder)->run();

    expect($mode('statutory.ch.qr_bill.receipt'))->toBe('HARD_BLOCK');
});

it('covers every statutory key of the localization engine with a HARD_BLOCK rule', function (): void {
    $patterns = array_column(array_filter(FiscalProtectionRules::rules(), static fn (array $rule): bool => $rule['mode'] === FiscalProtectionRules::HARD_BLOCK), 'pattern');

    expect($patterns)->toContain('statutory.ch.%', 'statutory.it.%');

    foreach (LocalizationStatutoryTranslations::keys() as $key) {
        expect(str_starts_with($key, 'statutory.ch.') || str_starts_with($key, 'statutory.it.'))->toBeTrue("No HARD_BLOCK rule for {$key}");
    }
});

it('has the customizer texts in the four languages with the same keys and placeholders', function (): void {
    $validator = new IcuPlaceholderValidator;
    $english = I18nCustomizerFrontendTranslations::all('en');

    expect($english)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = I18nCustomizerFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($english));

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale} {$key} is empty");
            expect($validator->validate($english[$key], $text)->isValid())->toBeTrue("{$locale} {$key} has other placeholders than English");
        }
    }
});

it('has no key in common with the base dictionary and registers the texts in the frontend seeder', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $base = app(TranslationSeeder::class)->dictionary($locale);
        $own = I18nCustomizerFrontendTranslations::all($locale);

        expect(array_intersect_key($base, $own))->toBe([]);
        expect(FrontendTranslationSeeder::dictionary($locale))->toHaveKey('I18N_CUSTOMIZER.DRAWER.TITLE');
    }
});

it('seeds the four vertical presets for the five locales, idempotently, with keys that exist', function (): void {
    (new VerticalTerminologyPresetSeeder)->run();
    $hashes = DB::table('vertical_terminology_presets')->pluck('version_hash', 'vertical_code')->all();

    (new VerticalTerminologyPresetSeeder)->run();

    expect(DB::table('vertical_terminology_presets')->count())->toBe(4)
        ->and(DB::table('vertical_terminology_presets')->pluck('version_hash', 'vertical_code')->all())->toBe($hashes)
        ->and(array_keys($hashes))->toEqualCanonicalizing(['FUNERAL_140', 'LEGAL_157', 'REAL_ESTATE_132', 'CONSTRUCTION_110'])
        ->and(DB::table('vertical_terminology_presets')->whereNotNull('tenant_id')->count())->toBe(0);

    $dictionaryEn = FrontendTranslationSeeder::dictionary('en') + app(TranslationSeeder::class)->dictionary('en');
    $own = I18nCustomizerFrontendTranslations::all('en');

    foreach (DB::table('vertical_terminology_presets')->get() as $preset) {
        $dictionaries = json_decode($preset->locale_dictionaries_json, true);

        expect(array_keys($dictionaries))->toBe(['it-CH', 'it-IT', 'de-CH', 'fr-CH', 'en-US'])
            ->and($own)->toHaveKeys([$preset->name_key, $preset->description_key]);

        foreach ($dictionaries as $texts) {
            expect(array_keys($texts))->toBe(array_keys($dictionaries['it-CH']));

            foreach ($texts as $key => $text) {
                expect($dictionaryEn)->toHaveKey($key);
                expect(str_starts_with($key, 'statutory.'))->toBeFalse();
                expect(trim($text))->not->toBe('');
            }
        }
    }
});

it('registers the new seeders in the database seeder', function (): void {
    $source = (string) file_get_contents(database_path('seeders/DatabaseSeeder.php'));

    expect($source)->toContain('FiscalProtectedKeysSeeder::class')
        ->and($source)->toContain('VerticalTerminologyPresetSeeder::class');
});
