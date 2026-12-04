<?php

declare(strict_types=1);

use App\Services\Privacy\PersonalDataAnonymizer;
use App\Services\Privacy\PersonalDataRegistry;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Database\Seeders\SandboxProvisioning\DemoUiContentCatalog;
use Modules\SandboxProvisioning\Application\Services\PiiMasker;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;
use Modules\SandboxProvisioning\Domain\Enums\SinkholeChannel;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Modules\SandboxProvisioning\Seeding\DeterministicRandom;

function maskerUnderTest(): PiiMasker
{
    return new PiiMasker(new PersonalDataRegistry, new PersonalDataAnonymizer);
}

function ibanIsValid(string $iban): bool
{
    $rearranged = substr($iban, 4).substr($iban, 0, 4);
    $numeric = '';

    foreach (str_split($rearranged) as $character) {
        $numeric .= ctype_alpha($character) ? (string) (ord($character) - 55) : $character;
    }

    $remainder = 0;

    foreach (str_split($numeric) as $digit) {
        $remainder = ($remainder * 10 + (int) $digit) % 97;
    }

    return $remainder === 1;
}

test('the PII masker is deterministic per salt, row and column and different across rows', function (): void {
    $masker = maskerUnderTest();
    $meta = ['type' => 'varchar', 'nullable' => true, 'length' => 255];

    expect($masker->neutralize('email', 'row-1', $meta, 'salt'))->toBe($masker->neutralize('email', 'row-1', $meta, 'salt'))
        ->and($masker->neutralize('email', 'row-1', $meta, 'salt'))->not->toBe($masker->neutralize('email', 'row-2', $meta, 'salt'))
        ->and($masker->neutralize('email', 'row-1', $meta, 'salt'))->not->toBe($masker->neutralize('email', 'row-1', $meta, 'other-salt'));
});

test('the masked values keep the shape of the data: undeliverable e-mail, valid IBAN, AHV with check digit, Codice Fiscale pattern, phone, dates', function (): void {
    $masker = maskerUnderTest();
    $text = ['type' => 'varchar', 'nullable' => true, 'length' => null];

    expect($masker->neutralize('email', 'a', $text, 's'))->toEndWith('@sandbox.invalid')
        ->and(ibanIsValid((string) $masker->neutralize('iban', 'a', ['type' => 'varchar', 'nullable' => true, 'length' => 34], 's')))->toBeTrue()
        ->and((string) $masker->neutralize('iban', 'a', ['type' => 'varchar', 'nullable' => true, 'length' => 34], 's'))->toStartWith('CH')
        ->and((string) $masker->neutralize('qr_iban', 'b', ['type' => 'varchar', 'nullable' => true, 'length' => 21], 's'))->toHaveLength(21)
        ->and($masker->neutralize('fiscal_code', 'a', $text, 's'))->toMatch('/^[A-Z]{6}\d{2}[A-Z]\d{2}[A-Z]\d{3}[A-Z]$/')
        ->and($masker->neutralize('ahv_number', 'a', $text, 's'))->toMatch('/^756\.\d{4}\.\d{4}\.\d{2}$/')
        ->and($masker->neutralize('phone', 'a', $text, 's'))->toStartWith('+41 91 ')
        ->and($masker->neutralize('birth_date', 'a', ['type' => 'date', 'nullable' => true, 'length' => null], 's'))->toBe('1980-01-01')
        ->and($masker->neutralize('street', 'a', $text, 's'))->toStartWith('Via Anonima')
        ->and(mb_strlen((string) $masker->neutralize('notes', 'a', ['type' => 'varchar', 'nullable' => true, 'length' => 6], 's')))->toBe(6);
});

test('the Swiss IBAN generator also produces Italian IBANs for long columns, both with valid check digits', function (): void {
    $masker = maskerUnderTest();

    foreach ([1, 99, 123456789012, 7] as $number) {
        expect(ibanIsValid($masker->iban($number)))->toBeTrue()
            ->and(ibanIsValid($masker->iban($number, 27)))->toBeTrue();
    }
});

test('the AHV number ends with the EAN-13 check digit', function (): void {
    $digits = str_replace('.', '', maskerUnderTest()->ahv(123456789));
    $sum = 0;

    foreach (str_split(substr($digits, 0, 12)) as $index => $digit) {
        $sum += (int) $digit * ($index % 2 === 0 ? 1 : 3);
    }

    expect($digits)->toHaveLength(13)->and((int) $digits[12])->toBe((10 - $sum % 10) % 10);
});

test('the deterministic random source repeats for a seed and stays in range', function (): void {
    $a = new DeterministicRandom('ch-ticino-precision');
    $b = new DeterministicRandom('ch-ticino-precision');
    $other = new DeterministicRandom('it-meccanica-lombarda');

    $first = array_map(fn () => $a->int(1, 1000), range(1, 20));

    expect($first)->toBe(array_map(fn () => $b->int(1, 1000), range(1, 20)))
        ->and($first)->not->toBe(array_map(fn () => $other->int(1, 1000), range(1, 20)))
        ->and(min($first))->toBeGreaterThanOrEqual(1)->and(max($first))->toBeLessThanOrEqual(1000)
        ->and($a->money(10, 20))->toBeBetween(10, 20)
        ->and($a->pick(['x', 'y', 'z']))->toBeIn(['x', 'y', 'z'])
        ->and($a->shuffle([1, 2, 3, 4]))->toHaveCount(4);
});

test('the personas map to the roles of config/permissions.php and every environment type has a badge', function (): void {
    $known = array_keys(config('permissions.modules'));

    expect(DemoPersona::codes())->toBe(['CEO', 'CFO', 'SalesAgent', 'WarehouseManager', 'HRManager', 'ExternalAccountant', 'Employee'])
        ->and(DemoPersona::Ceo->role())->toBe('owner')
        ->and(DemoPersona::ExternalAccountant->role())->toBe('external_fiduciary')
        ->and(EnvironmentType::PublicEvaluatorDemoCh->badgeCode())->toBe('DEMO_CH')
        ->and(EnvironmentType::PublicEvaluatorDemoIt->badgeCode())->toBe('DEMO_IT')
        ->and(EnvironmentType::DualHoldingDemoChIt->badgeCode())->toBe('HOLDING_CH_IT')
        ->and(EnvironmentType::ClonedProductionSandbox->badgeCode())->toBe('STAGING_SANDBOX_PII_MASKED')
        ->and(EnvironmentType::ClonedProductionSandbox->badgeCode(false))->toBe('STAGING_SANDBOX')
        ->and($known)->toContain('sandbox_demo')->toContain('sandbox_admin');

    foreach (DemoPersona::cases() as $persona) {
        expect(json_encode(config('permissions.modules')))->toContain('"'.$persona->role().'"');
    }
});

test('outbound URLs are classified into sink-hole channels', function (): void {
    expect(SinkholeChannel::fromUrl('https://api.invoicetronic.com/v1/send'))->toBe(SinkholeChannel::Sdi)
        ->and(SinkholeChannel::fromUrl('https://ebill.postfinance.ch/api'))->toBe(SinkholeChannel::Ebill)
        ->and(SinkholeChannel::fromUrl('https://psd2.example-bank.ch/v1/payments'))->toBe(SinkholeChannel::Banking)
        ->and(SinkholeChannel::fromUrl('https://hooks.cliente.example/in'))->toBe(SinkholeChannel::Webhook)
        ->and(SinkholeChannel::fromUrl('https://example.org/'))->toBe(SinkholeChannel::Http);
});

test('the aggregate behaviours: expiry, reset eligibility, production guard and access token', function (): void {
    $environment = new SandboxEnvironment([
        'sandbox_tenant_id' => 'aaaaaaaa-0000-7000-8000-000000000001',
        'source_production_tenant_id' => 'bbbbbbbb-0000-7000-8000-000000000002',
        'status' => 'ready',
        'expires_at' => now()->addHour(),
        'access_token_hash' => SandboxEnvironment::hashToken('secret'),
    ]);

    expect($environment->isExpired())->toBeFalse()
        ->and($environment->canReset())->toBeTrue()
        ->and($environment->hasAccessToken('secret'))->toBeTrue()
        ->and($environment->hasAccessToken('wrong'))->toBeFalse()
        ->and($environment->secondsRemaining())->toBeGreaterThan(3500)
        ->and($environment->isExpired(now()->addHours(2)))->toBeTrue();

    $environment->validateNotProduction();

    expect(fn () => $environment->validateNotProduction('bbbbbbbb-0000-7000-8000-000000000002'))->toThrow(Exception::class);

    $environment->status = EnvironmentStatus::Provisioning;

    expect($environment->canReset())->toBeFalse();
});

test('the demo texts exist in the four languages for every key and the placeholders match across languages', function (): void {
    foreach (DemoUiContentCatalog::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4);

        preg_match_all('/\{(\w+)\}/', $texts[0], $placeholders);

        foreach ($texts as $index => $text) {
            expect(trim($text))->not->toBe('', "{$key} is empty in language {$index}");
            preg_match_all('/\{(\w+)\}/', $text, $found);

            expect($found[1])->toEqualCanonicalizing($placeholders[1], "{$key}: placeholders differ in language {$index}");
        }
    }

    foreach (['launcher', 'progress', 'banner', 'reset', 'sinkhole', 'admin'] as $group) {
        expect(array_filter(array_keys(DemoUiContentCatalog::definitions()), fn (string $key): bool => str_starts_with($key, $group.'.')))->not->toBe([]);
    }
});

test('the blueprints describe the Swiss, the Italian and the holding demo with twelve months of history and seven personas in four languages', function (): void {
    $definitions = DemoBlueprintCatalog::definitions();

    expect(array_column($definitions, 'code'))->toBe([DemoBlueprintCatalog::CODE_CH, DemoBlueprintCatalog::CODE_IT, DemoBlueprintCatalog::CODE_HOLDING]);

    foreach ($definitions as $definition) {
        expect($definition['historical_months_to_generate'])->toBe(12)
            ->and($definition['persona_definitions'])->toHaveCount(7)
            ->and(array_keys($definition['localized_titles']))->toBe(['it', 'en', 'de', 'fr'])
            ->and(array_keys($definition['localized_descriptions']))->toBe(['it', 'en', 'de', 'fr']);

        foreach ($definition['persona_definitions'] as $persona) {
            expect(array_keys($persona['labels']))->toBe(['it', 'en', 'de', 'fr'])->and($persona['description'] ?? $persona['descriptions'])->not->toBeEmpty();
        }
    }

    expect($definitions[0]['company_profile']['name'])->toBe('Ticino Precision SA')
        ->and($definitions[0]['company_profile']['vat_rates'])->toBe(['standard' => 8.1, 'reduced' => 2.6, 'accommodation' => 3.8])
        ->and($definitions[1]['company_profile']['name'])->toBe('Meccanica Lombarda S.r.l.')
        ->and($definitions[2]['holding_members'])->toBe(['parent' => DemoBlueprintCatalog::CODE_CH, 'subsidiary' => DemoBlueprintCatalog::CODE_IT]);
});
