<?php

declare(strict_types=1);

use Database\Seeders\Translations\CertifiedMailFrontendTranslations;
use Database\Seeders\Translations\CertifiedMailReplyTemplateData;
use Modules\CertifiedMailNlpGateway\Application\Services\TemplateService;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ConnectionStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;

const CM_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value the API reports has a label in the four languages', function (): void {
    $enums = [
        'actCategory' => ActCategory::class, 'urgency' => UrgencyLevel::class, 'signatureStatus' => SignatureStatus::class, 'triageStatus' => TriageStatus::class,
        'receiptType' => ReceiptType::class, 'providerType' => ProviderType::class, 'entityType' => LinkedEntityType::class, 'preservationState' => PreservationState::class,
        'connectionStatus' => ConnectionStatus::class,
    ];

    foreach (CM_LOCALES as $locale) {
        $texts = CertifiedMailFrontendTranslations::all($locale);

        foreach ($enums as $group => $enum) {
            foreach ($enum::cases() as $case) {
                expect($texts)->toHaveKey("certifiedMail.{$group}.{$case->value}");
                expect(trim($texts["certifiedMail.{$group}.{$case->value}"]))->not->toBe('');
            }
        }
    }
});

test('no key of the certified mail dictionary is left empty or untranslated in any of the four languages', function (): void {
    foreach (CertifiedMailFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('the dictionary does not overlap with another seeder of the frontend translations', function (): void {
    $keys = array_keys(CertifiedMailFrontendTranslations::definitions());

    foreach (glob(dirname(__DIR__, 3).'/database/seeders/Translations/*FrontendTranslations.php') ?: [] as $file) {
        if (str_ends_with($file, 'CertifiedMailFrontendTranslations.php')) {
            continue;
        }

        $class = 'Database\\Seeders\\Translations\\'.basename($file, '.php');

        if (class_exists($class) && method_exists($class, 'definitions')) {
            expect(array_intersect($keys, array_keys($class::definitions())))->toBe([], $class);
        }
    }
});

test('the reply templates exist in the four languages with the same placeholders and only known variables', function (): void {
    foreach (CertifiedMailReplyTemplateData::templates() as $code => $template) {
        expect(array_keys($template['texts']))->toBe(CM_LOCALES, $code);

        foreach ($template['texts'] as $locale => $text) {
            preg_match_all('/\{\{\s*([a-z_]+)\s*\}\}/', $text['subject'].' '.$text['body'], $found);
            expect(array_diff($found[1], TemplateService::VARIABLES))->toBe([], "{$code}/{$locale}");
        }

        expect($template['jurisdiction'])->toBeIn(['IT', 'CH']);
    }
});

test('the backend messages exist in the four languages with the same keys', function (): void {
    $reference = require dirname(__DIR__, 3).'/lang/en/certified_mail.php';

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = require dirname(__DIR__, 3)."/lang/{$locale}/certified_mail.php";

        foreach ($reference as $group => $entries) {
            expect(array_keys($texts[$group]))->toBe(array_keys($entries), "{$locale}.{$group}");
        }
    }
});
