<?php

declare(strict_types=1);

use Database\Seeders\Translations\GrantsCatalogTranslations;
use Database\Seeders\Translations\GrantsUiFrontendTranslations;
use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Enums\ContributionType;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Enums\EnergyTier;
use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Domain\Enums\Light;
use Modules\GrantsInnovation\Domain\Enums\Pillar;
use Modules\GrantsInnovation\Domain\Enums\ProjectStatus;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Domain\Enums\PvTier;
use Modules\GrantsInnovation\Domain\Enums\QuotaStatus;
use Modules\GrantsInnovation\Domain\Enums\TimesheetStatus;
use Modules\GrantsInnovation\Domain\Services\RegularizationPlanner;

const GR_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
 */
function grDefinitions(): array
{
    return GrantsCatalogTranslations::definitions() + GrantsUiFrontendTranslations::definitions();
}

test('the catalogue and the screen texts share no key', function (): void {
    expect(array_intersect_key(GrantsCatalogTranslations::definitions(), GrantsUiFrontendTranslations::definitions()))->toBe([]);
});

test('every text exists in the four languages', function (): void {
    foreach (grDefinitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' in '.GR_LOCALES[$index]);
        }
    }

    foreach (GR_LOCALES as $locale) {
        expect(array_keys(GrantsCatalogTranslations::all($locale)))->toBe(array_keys(GrantsCatalogTranslations::all('it')))
            ->and(array_keys(GrantsUiFrontendTranslations::all($locale)))->toBe(array_keys(GrantsUiFrontendTranslations::all('it')));
    }
});

test('the placeholders are the same in the four languages', function (): void {
    foreach (grDefinitions() as $key => $tuple) {
        preg_match_all('/\{[a-z_]+\}|:[a-z_]+/', $tuple[1], $english);

        foreach ([0, 2, 3] as $index) {
            preg_match_all('/\{[a-z_]+\}|:[a-z_]+/', $tuple[$index], $other);
            $expected = array_unique($english[0]);
            $actual = array_unique($other[0]);
            sort($expected);
            sort($actual);

            expect($actual)->toBe($expected, "{$key} in ".GR_LOCALES[$index]);
        }
    }
});

test('an unsupported language is refused', function (): void {
    expect(fn () => GrantsCatalogTranslations::all('es'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => GrantsUiFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('every enumeration value has a label', function (): void {
    $enums = [
        'PROJECT_TYPE' => ProjectType::class, 'PROJECT_STATUS' => ProjectStatus::class, 'CONTRIBUTION_TYPE' => ContributionType::class,
        'TIMESHEET_STATUS' => TimesheetStatus::class, 'COMPLIANCE_STATUS' => ComplianceStatus::class, 'QUOTA_STATUS' => QuotaStatus::class,
        'ENERGY_TIER' => EnergyTier::class, 'PV_TIER' => PvTier::class, 'GSE_STATUS' => GseStatus::class, 'DOSSIER_STATUS' => DossierStatus::class,
        'LIGHT' => Light::class, 'PILLAR' => Pillar::class,
    ];
    $definitions = grDefinitions();

    foreach ($enums as $name => $enum) {
        foreach ($enum::values() as $value) {
            expect($definitions)->toHaveKey("GRANTS.V.{$name}.{$value}");
        }
    }
});

test('every regularisation document and step has a text', function (): void {
    $definitions = grDefinitions();

    foreach (RegularizationPlanner::DOCUMENT_TYPES as $type) {
        expect($definitions)->toHaveKey("GRANTS.REG.DOC.{$type}");
    }

    $planner = new RegularizationPlanner;

    foreach (RegularizationPlanner::DOCUMENT_TYPES as $type) {
        foreach ($planner->plan(ComplianceStatus::MissingBoth, $type, 'J12F24000010001', 'clause')['steps'] as $step) {
            expect($definitions)->toHaveKey("GRANTS.REG.STEP.{$step}");
        }
    }
});

test('every error code and API message used by the module has a text', function (): void {
    $definitions = grDefinitions();
    $source = '';

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/108_GrantsInnovation/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            $source .= (string) file_get_contents($file->getPathname());
        }
    }

    preg_match_all("/because\('([a-z0-9_]+)'/", $source, $errors);
    preg_match_all("/'(timesheet_not_submitted|already_signed)'/", $source, $ternaries);
    preg_match_all("/message\('([a-z0-9_]+)'\)/", $source, $messages);

    expect($errors[1])->not->toBeEmpty()->and($messages[1])->not->toBeEmpty();

    foreach (array_unique(array_merge($errors[1], $ternaries[1])) as $code) {
        expect($definitions)->toHaveKey("GRANTS.ERR.{$code}");
    }

    foreach (array_unique($messages[1]) as $key) {
        expect($definitions)->toHaveKey("GRANTS.MSG.{$key}");
    }
});

test('every pillar reason has a text', function (): void {
    $definitions = grDefinitions();
    $source = (string) file_get_contents(dirname(__DIR__, 3).'/modules/108_GrantsInnovation/src/Domain/Services/PillarEvaluator.php');

    preg_match_all("/result\(Light::\w+, '([a-z_]+)'\)/", $source, $reasons);

    expect($reasons[1])->not->toBeEmpty();

    foreach (array_unique($reasons[1]) as $reason) {
        expect($definitions)->toHaveKey("GRANTS.PILLAR.REASON.{$reason}");
    }
});

test('every field of the form requests has a name and every rule a validation text', function (): void {
    $definitions = grDefinitions();
    $rules = [];

    foreach (glob(dirname(__DIR__, 3).'/modules/108_GrantsInnovation/src/Http/Requests/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        if (! preg_match('/function rules\(\)[^{]*\{(.*?)\n    \}/s', $source, $body)) {
            continue;
        }

        preg_match_all("/^\s*'([A-Za-z0-9_.*]+)'\s*=>/m", $body[1], $fields);

        foreach ($fields[1] as $field) {
            expect($definitions)->toHaveKey("GRANTS.FIELD.{$field}");
        }

        preg_match_all("/'(required|string|max|min|between|numeric|integer|date|after_or_equal|uuid|boolean|regex)[':]/", $body[1], $names);
        $rules = array_merge($rules, $names[1]);

        if (str_contains($body[1], 'Rule::in')) {
            $rules[] = 'in';
        }

        if (str_contains($body[1], 'Rule::enum')) {
            $rules[] = 'enum';
        }
    }

    foreach (array_unique($rules) as $rule) {
        expect($definitions)->toHaveKey("GRANTS.VAL.{$rule}");
    }
});
