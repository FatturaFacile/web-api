<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\PagoPaEbillHubCatalogTranslations;
use Database\Seeders\Translations\PagoPaEbillHubUiFrontendTranslations;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Enums\EbillNetwork;
use Modules\PagoPaEbillHub\Domain\Enums\FallbackChannel;
use Modules\PagoPaEbillHub\Domain\Enums\FdrStatus;
use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Enums\HubTransmissionStatus;
use Modules\PagoPaEbillHub\Domain\Enums\InstallmentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaTransport;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\ReconState;
use Modules\PagoPaEbillHub\Domain\Enums\SplitKind;
use Modules\PagoPaEbillHub\Domain\Enums\SubscriptionStatus;

const HUB_LOCALES = ['it', 'en', 'de', 'fr'];

it('serves the screens and the catalog of the hub in the four languages with the same keys', function (): void {
    $reference = null;

    foreach (HUB_LOCALES as $locale) {
        $keys = array_keys(PagoPaEbillHubCatalogTranslations::all($locale) + PagoPaEbillHubUiFrontendTranslations::all($locale));
        sort($keys);
        $reference ??= $keys;

        expect($keys)->toBe($reference, "Keys of {$locale} differ from it");
    }
});

it('keeps the catalog and the screen dictionaries apart', function (): void {
    foreach (HUB_LOCALES as $locale) {
        $overlap = array_keys(array_intersect_key(PagoPaEbillHubCatalogTranslations::all($locale), PagoPaEbillHubUiFrontendTranslations::all($locale)));

        expect($overlap)->toBe([], "Keys defined twice in {$locale}: ".implode(', ', array_slice($overlap, 0, 5)));
    }
});

it('has no empty text in any language', function (): void {
    foreach (HUB_LOCALES as $locale) {
        foreach (PagoPaEbillHubCatalogTranslations::all($locale) + PagoPaEbillHubUiFrontendTranslations::all($locale) as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale} {$key} is empty");
        }
    }
});

it('registers the hub dictionaries in the frontend translation seeder', function (): void {
    foreach (HUB_LOCALES as $locale) {
        $dictionary = FrontendTranslationSeeder::dictionary($locale);

        expect($dictionary)->toHaveKey('PAGOPA.V.GPD_STATUS.published')
            ->and($dictionary)->toHaveKey('EBILL_HUB.V.TX_STATUS.fallback_triggered')
            ->and($dictionary)->toHaveKey('NAV.FISCAL_PAGOPA_EBILL');
    }
});

it('labels every value of every enumeration the screens show', function (): void {
    $families = [
        'PAGOPA.V.AUX_DIGIT' => AuxDigit::values(),
        'PAGOPA.V.GPD_STATUS' => GpdSyncStatus::values(),
        'PAGOPA.V.PAYMENT_STATUS' => PaymentStatus::values(),
        'PAGOPA.V.FDR_STATUS' => FdrStatus::values(),
        'PAGOPA.V.INSTALLMENT_STATUS' => InstallmentStatus::values(),
        'PAGOPA.V.TRANSPORT' => PagoPaTransport::values(),
        'PAGOPA.V.SPLIT_KIND' => SplitKind::values(),
        'PAGOPA.V.RECON_STATE' => ReconState::values(),
        'EBILL_HUB.V.SUB_STATUS' => SubscriptionStatus::values(),
        'EBILL_HUB.V.TX_STATUS' => HubTransmissionStatus::values(),
        'EBILL_HUB.V.FALLBACK' => FallbackChannel::values(),
        'EBILL_HUB.V.NETWORK' => EbillNetwork::values(),
    ];

    foreach (HUB_LOCALES as $locale) {
        $catalog = PagoPaEbillHubCatalogTranslations::all($locale);

        foreach ($families as $prefix => $values) {
            foreach ($values as $value) {
                expect($catalog)->toHaveKey("{$prefix}.{$value}");
            }
        }
    }
});

it('serves every API code of the language file to the client, with {placeholders}', function (): void {
    foreach (HUB_LOCALES as $locale) {
        $lang = require lang_path("{$locale}/pagopa_ebill_hub.php");
        $catalog = PagoPaEbillHubCatalogTranslations::all($locale);

        foreach (['messages' => 'MSG', 'errors' => 'ERR'] as $group => $family) {
            foreach (array_keys($lang[$group]) as $code) {
                $key = collect(['PAGOPA', 'EBILL_HUB'])->map(fn (string $scope): string => "{$scope}.{$family}.{$code}")->first(fn (string $candidate): bool => isset($catalog[$candidate]));

                expect($key)->not->toBeNull("{$locale} {$family} {$code} is not served to the client");
                expect($catalog[$key])->not->toMatch('/:[a-z_]+/');
            }
        }
    }
});
