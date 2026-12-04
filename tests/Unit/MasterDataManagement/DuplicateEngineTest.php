<?php

declare(strict_types=1);

use Modules\MasterDataManagement\Domain\Enums\LegalForm;
use Modules\MasterDataManagement\Domain\Enums\MatchReason;
use Modules\MasterDataManagement\Domain\Enums\RegistryQueryType;
use Modules\MasterDataManagement\Domain\Enums\RegistryScope;
use Modules\MasterDataManagement\Domain\Enums\VatActiveStatus;
use Modules\MasterDataManagement\Domain\Services\DuplicateScorer;
use Modules\MasterDataManagement\Domain\Services\NameNormalizer;
use Modules\MasterDataManagement\Domain\Services\PartnerKeyNormalizer;
use Modules\MasterDataManagement\Domain\Services\PhoneticEncoder;
use Modules\MasterDataManagement\Domain\Services\TrigramSimilarity;
use Modules\MasterDataManagement\Domain\ValueObjects\PartnerFingerprint;
use Modules\MasterDataManagement\Domain\ValueObjects\RegistryLookupQuery;

test('the name normaliser drops punctuation, accents and legal entity suffixes', function (): void {
    expect(NameNormalizer::normalize('Rossi Costruzioni S.r.l.'))->toBe('rossi costruzioni')
        ->and(NameNormalizer::normalize('ROSSI COSTRUZIONI SRL'))->toBe('rossi costruzioni')
        ->and(NameNormalizer::normalize('Müller & Söhne AG'))->toBe('muller sohne')
        ->and(NameNormalizer::normalize('Bianchi S.p.A.'))->toBe('bianchi')
        ->and(NameNormalizer::normalize('Alpina Sagl'))->toBe('alpina')
        ->and(NameNormalizer::normalize('Beta GmbH'))->toBe('beta')
        ->and(NameNormalizer::normalize('Società a responsabilità limitata Verdi'))->toBe('verdi')
        ->and(NameNormalizer::normalize('S.r.l.'))->toBe('srl')
        ->and(NameNormalizer::normalize(null))->toBe('');
});

test('the trigram similarity follows pg_trgm: identical names score 1 and unrelated names score near 0', function (): void {
    expect(TrigramSimilarity::between('rossi costruzioni', 'rossi costruzioni'))->toBe(1.0)
        ->and(TrigramSimilarity::between('rossi costruzioni', 'rosi costruzioni'))->toBeGreaterThan(0.6)
        ->and(TrigramSimilarity::between('rossi costruzioni', 'verdi giardini'))->toBeLessThan(0.15)
        ->and(TrigramSimilarity::between('', 'rossi'))->toBe(0.0);

    // pg_trgm("word") = {"  w", " wo", "wor", "ord", "rd "}: five trigrams for a four letter word padded as in PostgreSQL.
    expect(count(TrigramSimilarity::trigrams('word')))->toBe(5);
});

test('the phonetic key is the same for names that sound alike, whatever the word order', function (): void {
    expect(PhoneticEncoder::encode('mario rossi'))->toBe(PhoneticEncoder::encode('rossi mario'))
        ->and(PhoneticEncoder::encode('pizzeria da luigi'))->toBe(PhoneticEncoder::encode('pizeria da luigi'))
        ->and(PhoneticEncoder::encode('rossi'))->not->toBe(PhoneticEncoder::encode('bianchi'));
});

test('the key normaliser reduces VAT numbers, phones and mailboxes to comparable forms', function (): void {
    expect(PartnerKeyNormalizer::vat('IT 007.43110157'))->toBe('00743110157')
        ->and(PartnerKeyNormalizer::vat('00743110157'))->toBe('00743110157')
        ->and(PartnerKeyNormalizer::vat('CHE-116.281.710 MWST'))->toBe('CHE116281710')
        ->and(PartnerKeyNormalizer::vat('DE 123456789'))->toBe('123456789')
        ->and(PartnerKeyNormalizer::vat(''))->toBeNull()
        ->and(PartnerKeyNormalizer::phone('+39 02 1234567'))->toBe('021234567')
        ->and(PartnerKeyNormalizer::phone('0039 02 1234567'))->toBe('021234567')
        ->and(PartnerKeyNormalizer::phone('12345'))->toBeNull()
        ->and(PartnerKeyNormalizer::emailDomain('Info@Rossi-Costruzioni.it'))->toBe('rossi-costruzioni.it')
        ->and(PartnerKeyNormalizer::emailDomain('mario@gmail.com'))->toBeNull()
        ->and(PartnerKeyNormalizer::emailDomain('not an email'))->toBeNull();
});

test('the query detector tells a Swiss UID, a VAT number, a tax code and a company name apart', function (): void {
    $uid = RegistryLookupQuery::detect('CHE-116.281.710');
    $uidNoSeparators = RegistryLookupQuery::detect('che116281710 mwst');
    $vat = RegistryLookupQuery::detect('IT00743110157');
    $bareVat = RegistryLookupQuery::detect('00743110157');
    $german = RegistryLookupQuery::detect('DE 123 456 789');
    $tax = RegistryLookupQuery::detect('RSSMRA85T10A562S');
    $name = RegistryLookupQuery::detect('Rossi Costruzioni', RegistryScope::Italy);

    expect($uid->type)->toBe(RegistryQueryType::SwissUid)
        ->and($uid->normalized)->toBe('CHE-116.281.710')
        ->and($uid->country)->toBe('CH')
        ->and($uidNoSeparators->normalized)->toBe('CHE-116.281.710')
        ->and($vat->type)->toBe(RegistryQueryType::Vat)
        ->and($vat->normalized)->toBe('IT00743110157')
        ->and($bareVat->type)->toBe(RegistryQueryType::Vat)
        ->and($bareVat->normalized)->toBe('IT00743110157')
        ->and($german->type)->toBe(RegistryQueryType::Vat)
        ->and($german->country)->toBe('DE')
        ->and($tax->type)->toBe(RegistryQueryType::TaxCode)
        ->and($name->type)->toBe(RegistryQueryType::CompanyName)
        ->and($name->scope)->toBe(RegistryScope::Italy)
        ->and($name->allowsCountry('IT'))->toBeTrue()
        ->and($name->allowsCountry('CH'))->toBeFalse();
});

test('the cache key is stable for the same search and different for another scope', function (): void {
    expect(RegistryLookupQuery::detect('Rossi')->cacheKey())->toBe(RegistryLookupQuery::detect('Rossi')->cacheKey())
        ->and(RegistryLookupQuery::detect('Rossi')->cacheKey())->not->toBe(RegistryLookupQuery::detect('Rossi', RegistryScope::Italy)->cacheKey());
});

test('legal forms and company statuses are normalised from the text of the registries', function (): void {
    expect(LegalForm::fromText('S.r.l.'))->toBe(LegalForm::SRL)
        ->and(LegalForm::fromText('SOCIETA\' A RESPONSABILITA\' LIMITATA'))->toBe(LegalForm::SRL)
        ->and(LegalForm::fromText('S.p.A.'))->toBe(LegalForm::SPA)
        ->and(LegalForm::fromText('Sagl'))->toBe(LegalForm::Sagl_GmbH)
        ->and(LegalForm::fromText('GmbH'))->toBe(LegalForm::Sagl_GmbH)
        ->and(LegalForm::fromText('Aktiengesellschaft'))->toBe(LegalForm::SA_AG)
        ->and(LegalForm::fromText('SA'))->toBe(LegalForm::SA_AG)
        ->and(LegalForm::fromText('Ditta individuale'))->toBe(LegalForm::DittaIndividuale)
        ->and(LegalForm::fromText('Associazione'))->toBe(LegalForm::Other)
        ->and(VatActiveStatus::fromRegistryText('ATTIVA'))->toBe(VatActiveStatus::Active)
        ->and(VatActiveStatus::fromRegistryText('In Liquidazione'))->toBe(VatActiveStatus::Liquidation)
        ->and(VatActiveStatus::fromRegistryText('Cessata'))->toBe(VatActiveStatus::Ceased)
        ->and(VatActiveStatus::fromRegistryText('Inattiva'))->toBe(VatActiveStatus::Inactive)
        ->and(VatActiveStatus::fromRegistryText(null))->toBe(VatActiveStatus::Unknown);
});

/**
 * @param  array<string, mixed>  $attributes
 */
function mdmFingerprint(array $attributes, ?string $ibanIndex = null): PartnerFingerprint
{
    return PartnerFingerprint::fromAttributes($attributes, $ibanIndex);
}

test('the same VAT number is a certain duplicate whatever the spelling and the name', function (): void {
    $match = (new DuplicateScorer)->score(
        mdmFingerprint(['company_name' => 'Rossi Costruzioni Srl', 'vat_number' => 'IT00743110157']),
        mdmFingerprint(['company_name' => 'Impresa Edile F.lli Rossi', 'vat_number' => '007 43110157']),
    );

    expect($match)->not->toBeNull()
        ->and($match->similarityScorePercentage)->toBe(100.0)
        ->and($match->reasonValues())->toContain(MatchReason::ExactVatMatch->value);
});

test('a Swiss UID matches the same number stored as a VAT number with its suffix', function (): void {
    $match = (new DuplicateScorer)->score(
        mdmFingerprint(['company_name' => 'Alpina', 'uid_number' => 'CHE-116.281.710']),
        mdmFingerprint(['company_name' => 'Alpina SA', 'vat_number' => 'CHE-116.281.710 MWST']),
    );

    expect($match?->reasonValues())->toContain(MatchReason::ExactVatMatch->value);
});

test('a similar name scores by trigram similarity and a corroborating phone raises the score', function (): void {
    $scorer = new DuplicateScorer;
    $nameOnly = $scorer->score(
        mdmFingerprint(['company_name' => 'Rossi Costruzioni S.r.l.']),
        mdmFingerprint(['company_name' => 'Rosi Costruzioni']),
    );
    $withPhone = $scorer->score(
        mdmFingerprint(['company_name' => 'Rossi Costruzioni S.r.l.', 'phone' => '+39 02 1234567']),
        mdmFingerprint(['company_name' => 'Rosi Costruzioni', 'phone' => '02 1234567']),
    );

    expect($nameOnly)->not->toBeNull()
        ->and($nameOnly->reasonValues())->toContain(MatchReason::FuzzyNameTrigram->value)
        ->and($nameOnly->similarityScorePercentage)->toBeGreaterThan(50.0)->toBeLessThan(100.0)
        ->and($withPhone->reasonValues())->toContain(MatchReason::SamePhoneOrDomain->value)
        ->and($withPhone->similarityScorePercentage)->toBeGreaterThan($nameOnly->similarityScorePercentage);
});

test('the same IBAN and the same tax code are reported with their own reasons', function (): void {
    $match = (new DuplicateScorer)->score(
        mdmFingerprint(['company_name' => 'Uno', 'fiscal_code' => 'rssmra85t10a562s'], 'bidx-1'),
        mdmFingerprint(['company_name' => 'Due', 'fiscal_code' => 'RSSMRA85T10A562S'], 'bidx-1'),
    );

    expect($match?->reasonValues())->toContain(MatchReason::SameIban->value, MatchReason::ExactTaxCodeMatch->value)
        ->and($match->similarityScorePercentage)->toBeGreaterThanOrEqual(96.0);
});

test('names that only sound alike are a phonetic match even when their trigrams differ', function (): void {
    $match = (new DuplicateScorer(trigramFloor: 1.01))->score(
        mdmFingerprint(['company_name' => 'Mario Rossi']),
        mdmFingerprint(['company_name' => 'Rossi Mario']),
    );

    expect($match?->reasonValues())->toContain(MatchReason::PhoneticMatch->value);
});

test('unrelated partners and a shared free mailbox are not duplicates', function (): void {
    $scorer = new DuplicateScorer;

    expect($scorer->score(
        mdmFingerprint(['company_name' => 'Rossi Costruzioni', 'email' => 'a@gmail.com']),
        mdmFingerprint(['company_name' => 'Verdi Giardini', 'email' => 'b@gmail.com']),
    ))->toBeNull()
        ->and($scorer->score(
            mdmFingerprint(['company_name' => 'Rossi Costruzioni', 'email' => 'a@rossi.it']),
            mdmFingerprint(['company_name' => 'Verdi Giardini', 'email' => 'b@rossi.it']),
        )?->similarityScorePercentage)->toBe(40.0);
});
