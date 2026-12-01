<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Treasury\Models\F24DelegationLine;
use Modules\Treasury\Models\SddMandate;
use Modules\Treasury\Services\F24\F24RavvedimentoCalculator;
use Modules\Treasury\Services\Sdd\Pain008Message;
use Modules\Treasury\Services\Sdd\Pain008SchemaValidator;
use Modules\Treasury\Services\Sdd\Pain008Transaction;
use Modules\Treasury\Services\Sdd\Pain008XmlBuilder;
use Modules\Treasury\Services\Sdd\SddCollectionDates;
use Modules\Treasury\Services\Sdd\SddSequenceResolver;

function sddMessage(array $transactions, string $scheme = 'CORE', ?string $cuc = 'ABCD1234'): Pain008Message
{
    return new Pain008Message(
        messageId: 'MSG20261201000001',
        createdAt: CarbonImmutable::parse('2026-12-01 10:00:00'),
        scheme: $scheme,
        collectionDate: CarbonImmutable::parse('2026-12-17'),
        creditorName: 'Azienda Rossi S.r.l.',
        creditorIban: 'IT60X0542811101000000123456',
        creditorIdentifier: 'IT12ZZZ0000012345678901',
        transactions: $transactions,
        cuc: $cuc,
    );
}

function sddTransaction(string $id, string $amount, string $sequence, ?array $amendment = null, ?string $bic = null): Pain008Transaction
{
    return new Pain008Transaction($id, $amount, $sequence, 'RUM-'.$id, '2026-01-05', 'Mario Rossi', 'DE89370400440532013000', $bic, 'Fattura '.$id, $amendment);
}

test('the pain.008 file is valid against the bundled schema and groups the debits by sequence type', function (): void {
    $xml = (new Pain008XmlBuilder)->build(sddMessage([
        sddTransaction('A1', '100.50', 'FRST'),
        sddTransaction('A2', '20.00', 'RCUR'),
        sddTransaction('A3', '0.01', 'RCUR', ['original_mandate_id' => 'OLD-1', 'original_debtor_iban' => 'IT60X0542811101000000123456'], 'COBADEFFXXX'),
    ]));
    $document = new DOMDocument;
    $document->loadXML($xml);
    $xpath = new DOMXPath($document);
    $xpath->registerNamespace('p', Pain008XmlBuilder::NAMESPACE_URI);

    expect((new Pain008SchemaValidator)->errors($xml))->toBe([])
        ->and($xpath->evaluate('string(//p:GrpHdr/p:NbOfTxs)'))->toBe('3')
        ->and($xpath->evaluate('string(//p:GrpHdr/p:CtrlSum)'))->toBe('120.51')
        ->and($xpath->evaluate('string(//p:GrpHdr/p:InitgPty/p:Id/p:OrgId/p:Othr/p:Id)'))->toBe('ABCD1234')
        ->and($xpath->evaluate('string(//p:GrpHdr/p:InitgPty/p:Id/p:OrgId/p:Othr/p:Issr)'))->toBe('CBI')
        ->and($xpath->query('//p:PmtInf'))->toHaveCount(2)
        ->and($xpath->evaluate('string(//p:PmtInf[1]/p:PmtTpInf/p:SeqTp)'))->toBe('FRST')
        ->and($xpath->evaluate('string(//p:PmtInf[2]/p:PmtTpInf/p:SeqTp)'))->toBe('RCUR')
        ->and($xpath->evaluate('string(//p:PmtInf[2]/p:CtrlSum)'))->toBe('20.01')
        ->and($xpath->evaluate('string(//p:PmtInf[1]/p:PmtTpInf/p:LclInstrm/p:Cd)'))->toBe('CORE')
        ->and($xpath->evaluate('string(//p:PmtInf[1]/p:CdtrSchmeId/p:Id/p:PrvtId/p:Othr/p:Id)'))->toBe('IT12ZZZ0000012345678901')
        ->and($xpath->evaluate('string(//p:DrctDbtTxInf[p:PmtId/p:EndToEndId="A3"]/p:DrctDbtTx/p:MndtRltdInf/p:AmdmntInd)'))->toBe('true')
        ->and($xpath->evaluate('string(//p:DrctDbtTxInf[p:PmtId/p:EndToEndId="A3"]/p:DrctDbtTx/p:MndtRltdInf/p:AmdmntInfDtls/p:OrgnlMndtId)'))->toBe('OLD-1')
        ->and($xpath->evaluate('string(//p:DrctDbtTxInf[p:PmtId/p:EndToEndId="A1"]/p:DbtrAgt/p:FinInstnId/p:Othr/p:Id)'))->toBe('NOTPROVIDED')
        ->and($xpath->evaluate('string(//p:DrctDbtTxInf[p:PmtId/p:EndToEndId="A3"]/p:DbtrAgt/p:FinInstnId/p:BIC)'))->toBe('COBADEFFXXX');
});

test('a B2B file carries the B2B local instrument and an empty message is refused', function (): void {
    $xml = (new Pain008XmlBuilder)->build(sddMessage([sddTransaction('B1', '10.00', 'OOFF')], 'B2B', null));

    expect((new Pain008SchemaValidator)->errors($xml))->toBe([])
        ->and($xml)->toContain('<Cd>B2B</Cd>')
        ->and($xml)->toContain('<SeqTp>OOFF</SeqTp>')
        ->and($xml)->not->toContain('<Issr>CBI</Issr>')
        ->and(fn () => (new Pain008XmlBuilder)->build(sddMessage([])))->toThrow(InvalidArgumentException::class)
        ->and(fn () => (new Pain008XmlBuilder)->build(sddMessage([sddTransaction('B1', '10.00', 'OOFF')], 'XXXX')))->toThrow(InvalidArgumentException::class);
});

test('the schema validator names the violations of a tampered file', function (): void {
    $xml = (new Pain008XmlBuilder)->build(sddMessage([sddTransaction('A1', '100.50', 'FRST')]));
    $tampered = str_replace('<SeqTp>FRST</SeqTp>', '<SeqTp>NEXT</SeqTp>', $xml);

    expect((new Pain008SchemaValidator)->errors($tampered))->not->toBe([])
        ->and((new Pain008SchemaValidator)->errors('<not-xml'))->toBe(['The document is not well-formed XML.']);
});

test('free text is folded to the SEPA character set', function (): void {
    $transaction = new Pain008Transaction('A1', '1.00', 'RCUR', 'RUM-1', '2026-01-05', 'Müller & Söhne AG', 'DE89370400440532013000', null, 'Rechnung #12 für März');
    $xml = (new Pain008XmlBuilder)->build(sddMessage([$transaction]));

    expect((new Pain008SchemaValidator)->errors($xml))->toBe([])
        ->and($xml)->not->toContain('&amp;')
        ->and($xml)->not->toContain('#');
});

test('the sequence type follows the mandate: OOFF, FNAL, FRST until first used, then RCUR', function (): void {
    $resolver = new SddSequenceResolver;
    $mandate = new SddMandate(['sequence_mode' => SddMandate::RECURRENT, 'is_final' => false]);

    expect($resolver->resolve($mandate))->toBe('FRST');

    $mandate->first_submitted_at = CarbonImmutable::parse('2026-11-01');

    expect($resolver->resolve($mandate))->toBe('RCUR');

    $mandate->is_final = true;

    expect($resolver->resolve($mandate))->toBe('FNAL');

    $mandate->sequence_mode = SddMandate::ONE_OFF;

    expect($resolver->resolve($mandate))->toBe('OOFF');
});

test('collection dates skip weekends and TARGET holidays', function (): void {
    $day = static fn (string $date): CarbonImmutable => CarbonImmutable::parse($date);

    expect(SddCollectionDates::isBusinessDay($day('2026-12-02')))->toBeTrue()
        ->and(SddCollectionDates::isBusinessDay($day('2026-12-05')))->toBeFalse()
        ->and(SddCollectionDates::isBusinessDay($day('2026-12-25')))->toBeFalse()
        ->and(SddCollectionDates::isBusinessDay($day('2026-04-03')))->toBeFalse()
        ->and(SddCollectionDates::isBusinessDay($day('2026-04-06')))->toBeFalse()
        ->and(SddCollectionDates::isBusinessDay($day('2026-05-01')))->toBeFalse()
        ->and(SddCollectionDates::addBusinessDays($day('2026-12-24'), 1)->toDateString())->toBe('2026-12-28')
        ->and(SddCollectionDates::easter(2026)->toDateString())->toBe('2026-04-05');
});

test('ravvedimento adds the reduced penalty and the legal interest of a late payment', function (): void {
    $tax = new F24DelegationLine(['section' => 'erario', 'tax_code' => '1040', 'installment' => '0011', 'reference_year' => '2026', 'debit_amount' => '1000.00', 'credit_amount' => '0']);
    $calculator = new F24RavvedimentoCalculator;
    $due = CarbonImmutable::parse('2026-12-16');

    $sprint = $calculator->lines($tax, $due, $due->addDays(5), '2.50');
    $short = $calculator->lines($tax, $due, $due->addDays(20), '2.50');

    expect($sprint)->toHaveCount(2)
        ->and($sprint[0]['tax_code'])->toBe('8901')
        ->and($sprint[0]['line_kind'])->toBe('ravvedimento_penalty')
        ->and($sprint[0]['debit_amount'])->toBe('5.00')
        ->and($sprint[1]['tax_code'])->toBe('1989')
        ->and($sprint[1]['line_kind'])->toBe('ravvedimento_interest')
        ->and($sprint[1]['debit_amount'])->toBe('0.34')
        ->and($short[0]['debit_amount'])->toBe('15.00')
        ->and($short[1]['debit_amount'])->toBe('1.37')
        ->and($calculator->lines($tax, $due, $due, '2.50'))->toBe([])
        ->and($calculator->lines($tax, $due, $due->subDay(), '2.50'))->toBe([]);
});

test('ravvedimento interest is split at the year end and VAT uses its own tributo codes', function (): void {
    $vat = new F24DelegationLine(['section' => 'erario', 'tax_code' => '6012', 'installment' => '0012', 'reference_year' => '2026', 'debit_amount' => '1000.00', 'credit_amount' => '0']);
    $lines = (new F24RavvedimentoCalculator)->lines($vat, CarbonImmutable::parse('2026-12-20'), CarbonImmutable::parse('2027-01-10'), '2.50');

    expect($lines[0]['tax_code'])->toBe('8904')
        ->and($lines[1]['tax_code'])->toBe('1991')
        ->and($lines[1]['debit_amount'])->toBe('1.44');
});
