<?php

declare(strict_types=1);

use Database\Seeders\Translations\SolarOmFrontendTranslations;
use Modules\SolarOm\Domain\Enums\BillingSource;
use Modules\SolarOm\Domain\Enums\CampaignStatus;
use Modules\SolarOm\Domain\Enums\CampaignType;
use Modules\SolarOm\Domain\Enums\CleaningMethod;
use Modules\SolarOm\Domain\Enums\ComplianceStatus;
use Modules\SolarOm\Domain\Enums\ComplianceType;
use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Domain\Enums\ElementStatus;
use Modules\SolarOm\Domain\Enums\IecClass;
use Modules\SolarOm\Domain\Enums\PlantType;
use Modules\SolarOm\Domain\Enums\RmaStatus;
use Modules\SolarOm\Domain\Enums\WorkOrderStatus;

/**
 * @return list<string>
 */
function solarOmRefusalCodes(): array
{
    $root = dirname(__DIR__, 3).'/modules/92_SolarOm/src';
    $found = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator($root, FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            preg_match_all("/SolarOmException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches);
            $found = array_merge($found, $matches[1]);
        }
    }

    return array_values(array_unique($found));
}

it('has the four languages for every frontend key and no empty text', function (): void {
    $definitions = SolarOmFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('');
        }
    }

    $keys = array_keys($definitions);

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(SolarOmFrontendTranslations::all($locale)))->toBe($keys);
    }
});

it('rejects an unsupported locale', function (): void {
    SolarOmFrontendTranslations::all('es');
})->throws(InvalidArgumentException::class);

it('uses the same placeholders in every language', function (): void {
    foreach (SolarOmFrontendTranslations::definitions() as $key => $tuple) {
        $placeholders = array_map(static function (string $text): string {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return implode(',', $matches[1]);
        }, $tuple);

        expect(count(array_unique($placeholders)))->toBe(1, "{$key} has different placeholders per language");
    }
});

it('has a label for every value of every enumeration the API reports', function (): void {
    $keys = array_keys(SolarOmFrontendTranslations::definitions());
    $groups = [
        'plantType' => PlantType::values(),
        'elementStatus' => ElementStatus::values(),
        'defectType' => DefectType::values(),
        'iecClass' => IecClass::values(),
        'rmaStatus' => RmaStatus::values(),
        'workOrderStatus' => WorkOrderStatus::values(),
        'campaignType' => CampaignType::values(),
        'cleaningMethod' => CleaningMethod::values(),
        'campaignStatus' => CampaignStatus::values(),
        'complianceType' => ComplianceType::values(),
        'complianceStatus' => ComplianceStatus::values(),
        'billing' => array_values(array_diff(BillingSource::values(), ['washing_campaign', 'compliance_service'])),
    ];

    foreach ($groups as $group => $values) {
        foreach ($values as $value) {
            expect($keys)->toContain("solarOm.{$group}.{$value}");
        }
    }

    foreach (['hot_spot', 'bypass_diode', 'pid_delamination', 'open_string', 'healthy'] as $state) {
        expect($keys)->toContain("solarOm.moduleState.{$state}");
    }
});

it('names every refusal code of the module in the frontend dictionary and in the backend language files', function (): void {
    $keys = array_keys(SolarOmFrontendTranslations::definitions());
    $codes = solarOmRefusalCodes();
    expect($codes)->not->toBeEmpty();

    foreach ($codes as $code) {
        expect($keys)->toContain("solarOm.error.{$code}");

        foreach (['it', 'en', 'de', 'fr'] as $locale) {
            $lang = require dirname(__DIR__, 3)."/lang/{$locale}/solar_om.php";
            expect($lang['errors'])->toHaveKey($code);
        }
    }
});

it('keeps the same backend language keys in all four languages', function (): void {
    $flatten = static function (array $lines, string $prefix = '') use (&$flatten): array {
        $flat = [];

        foreach ($lines as $key => $value) {
            is_array($value) ? $flat += $flatten($value, "{$prefix}{$key}.") : $flat["{$prefix}{$key}"] = $value;
        }

        return $flat;
    };
    $reference = array_keys($flatten(require dirname(__DIR__, 3).'/lang/en/solar_om.php'));

    foreach (['it', 'de', 'fr'] as $locale) {
        $lang = $flatten(require dirname(__DIR__, 3)."/lang/{$locale}/solar_om.php");
        expect(array_keys($lang))->toBe($reference);

        foreach ($lang as $text) {
            expect(trim((string) $text))->not->toBe('');
        }
    }

    foreach (DefectType::values() as $value) {
        expect($reference)->toContain("defect_type.{$value}");
    }

    foreach (ComplianceType::values() as $value) {
        expect($reference)->toContain("compliance_type.{$value}");
    }
});
