<?php

declare(strict_types=1);

use Database\Seeders\Translations\CorporateInsuranceFrontendTranslations;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentBasis;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentStatus;
use Modules\CorporateInsurance\Domain\Enums\ClaimCostType;
use Modules\CorporateInsurance\Domain\Enums\ClaimDirection;
use Modules\CorporateInsurance\Domain\Enums\ClaimStatus;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Domain\Enums\DeferralStatus;
use Modules\CorporateInsurance\Domain\Enums\GeographicZone;
use Modules\CorporateInsurance\Domain\Enums\Jurisdiction;
use Modules\CorporateInsurance\Domain\Enums\PaymentFrequency;
use Modules\CorporateInsurance\Domain\Enums\PolicyCategory;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;
use Modules\CorporateInsurance\Domain\Enums\RiskClass;

const CI_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return list<string> the error codes the module throws
 */
function ciErrorCodes(): array
{
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/106_CorporateInsurance/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            preg_match_all("/InsuranceException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $found);
            array_push($codes, ...$found[1]);
        }
    }

    return array_values(array_unique($codes));
}

test('every text of the module exists in the four languages and is not empty', function (): void {
    $reference = array_keys(CorporateInsuranceFrontendTranslations::all('it'));
    expect($reference)->not->toBeEmpty();

    foreach (CI_LOCALES as $locale) {
        $texts = CorporateInsuranceFrontendTranslations::all($locale);
        expect(array_keys($texts))->toBe($reference);

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale}: {$key} is empty");
        }
    }
});

test('the placeholders of a text are the same in the four languages', function (): void {
    foreach (array_keys(CorporateInsuranceFrontendTranslations::all('it')) as $key) {
        $sets = array_map(static function (string $locale) use ($key): array {
            preg_match_all('/\{(\w+)\}/', CorporateInsuranceFrontendTranslations::all($locale)[$key], $found);
            sort($found[1]);

            return $found[1];
        }, CI_LOCALES);

        expect(array_unique(array_map('serialize', $sets)))->toHaveCount(1, "placeholders of {$key} differ between the languages");
    }
});

test('every enumeration value has a label in the dictionary', function (): void {
    $groups = [
        'policy_category' => PolicyCategory::values(), 'policy_status' => PolicyStatus::values(), 'payment_frequency' => PaymentFrequency::values(),
        'jurisdiction' => Jurisdiction::values(), 'adjustment_basis' => AdjustmentBasis::values(), 'adjustment_status' => AdjustmentStatus::values(),
        'covered_asset_type' => CoveredAssetType::values(), 'deferral_status' => DeferralStatus::values(), 'claim_direction' => ClaimDirection::values(),
        'claim_status' => ClaimStatus::values(), 'claim_cost_type' => ClaimCostType::values(), 'geographic_zone' => GeographicZone::values(), 'risk_class' => RiskClass::values(),
        'attachment_kind' => ['photo', 'appraisal', 'invoice', 'authority_report', 'other'], 'currency' => ['CHF', 'EUR'],
        'tax_kind' => ['INSURANCE_TAX', 'STAMP_DUTY'], 'vat_exemption' => ['ART_10_N_2_DPR_633_72', 'ART_21_CPV_2_N_18_LIVA'], 'direction' => ['payable', 'credit'],
    ];

    foreach (CI_LOCALES as $locale) {
        $texts = CorporateInsuranceFrontendTranslations::all($locale);

        foreach ($groups as $group => $values) {
            foreach ($values as $value) {
                expect($texts)->toHaveKey("corporate_insurance.enum.{$group}.{$value}");
            }
        }
    }
});

test('every domain error code has a client text and an API text in the four languages', function (): void {
    $codes = ciErrorCodes();
    expect($codes)->not->toBeEmpty();

    foreach (CI_LOCALES as $locale) {
        $client = CorporateInsuranceFrontendTranslations::all($locale);
        $api = require dirname(__DIR__, 3)."/lang/{$locale}/corporate_insurance.php";

        foreach ($codes as $code) {
            expect($client)->toHaveKey("corporate_insurance.error.{$code}")
                ->and($api['errors'])->toHaveKey($code);
        }
    }
});

test('the API message files of the four languages have the same keys', function (): void {
    $keys = array_map(static function (string $locale): array {
        $file = require dirname(__DIR__, 3)."/lang/{$locale}/corporate_insurance.php";
        $messages = array_keys($file['messages']);
        $errors = array_keys($file['errors']);
        sort($messages);
        sort($errors);

        return [$messages, $errors];
    }, CI_LOCALES);

    expect($keys[1])->toBe($keys[0])->and($keys[2])->toBe($keys[0])->and($keys[3])->toBe($keys[0]);
});

test('every message key the controllers use exists in the API files', function (): void {
    $used = [];

    foreach (glob(dirname(__DIR__, 3).'/modules/106_CorporateInsurance/src/Http/Controllers/*.php') ?: [] as $file) {
        preg_match_all("/message\('([a-z_]+)'\)/", (string) file_get_contents($file), $found);
        array_push($used, ...$found[1]);
    }

    $api = require dirname(__DIR__, 3).'/lang/en/corporate_insurance.php';

    expect(array_values(array_diff(array_unique($used), array_keys($api['messages']))))->toBe([]);
});
