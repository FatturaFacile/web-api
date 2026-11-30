<?php

declare(strict_types=1);

use Modules\OutpatientSurgeryClinic\Domain\Services\MediDataXmlGenerator;
use Modules\OutpatientSurgeryClinic\Domain\Services\SdoAsaFlowBuilder;
use Modules\OutpatientSurgeryClinic\Domain\Services\SistemaTsPayloadBuilder;

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mediDataInvoice(array $overrides = []): array
{
    return array_merge([
        'invoice_number' => 'INV-2027-0001', 'date' => '2027-03-02', 'currency' => 'CHF', 'language' => 'it', 'care_setting' => 'ambulatory', 'tariff_system' => 'tarmed',
        'provider' => ['name' => 'Clinica Demo SA', 'zsr' => 'Z123456', 'gln' => '7601000000001', 'canton' => 'TI'],
        'patient' => ['name' => 'Mario Rossi', 'birth_date' => '1975-04-12', 'insurance_number' => '756.1234.5678.97'],
        'treatment' => ['begin' => '2027-03-02', 'end' => '2027-03-02', 'reason' => 'disease'],
        'services' => [['code' => '39.0300', 'description' => 'Day surgery', 'quantity' => 1, 'points' => 1180.0, 'point_value' => 0.89, 'amount' => 1050.2]],
        'drg' => null,
        'payers' => [
            ['sequence' => 1, 'payer_type' => 'lamal', 'payer_name' => 'LAMal', 'covered' => 900.0, 'patient' => 150.2],
            ['sequence' => 2, 'payer_type' => 'self_pay', 'payer_name' => 'PT-ABC', 'covered' => 0.0, 'patient' => 150.2],
        ],
        'total' => 1050.2, 'patient_amount' => 150.2,
    ], $overrides);
}

test('the MediData payload of an ambulatory episode carries the provider, the patient, the payers and the TARMED records', function (): void {
    $xml = (new MediDataXmlGenerator)->generate(mediDataInvoice());

    $document = new DOMDocument;
    expect($document->loadXML($xml))->toBeTrue();

    $xpath = new DOMXPath($document);
    $xpath->registerNamespace('f', 'http://www.forum-datenaustausch.ch/invoice');

    expect($xpath->query('//f:biller')->item(0)?->attributes?->getNamedItem('zsr')?->nodeValue)->toBe('Z123456')
        ->and($xpath->query('//f:biller')->item(0)?->attributes?->getNamedItem('ean_party')?->nodeValue)->toBe('7601000000001')
        ->and($xpath->query('//f:patient')->item(0)?->attributes?->getNamedItem('birthdate')?->nodeValue)->toBe('1975-04-12')
        ->and($xpath->query('//f:record_tarmed'))->toHaveCount(1)
        ->and($xpath->query('//f:record_tarmed')->item(0)?->attributes?->getNamedItem('tariff_type')?->nodeValue)->toBe('001')
        ->and($xpath->query('//f:record_tarmed')->item(0)?->attributes?->getNamedItem('amount')?->nodeValue)->toBe('1050.20')
        ->and($xpath->query('//f:payer'))->toHaveCount(2)
        ->and($xpath->query('//f:balance')->item(0)?->attributes?->getNamedItem('amount_due')?->nodeValue)->toBe('150.20');
});

test('TARDOC services use the TARDOC record and the SwissDRG episode carries the cost weight times the base rate', function (): void {
    $tardoc = (new MediDataXmlGenerator)->generate(mediDataInvoice(['tariff_system' => 'tardoc']));
    expect($tardoc)->toContain('record_tardoc')->toContain('tariff_type="007"')->not->toContain('record_tarmed');

    $drg = (new MediDataXmlGenerator)->generate(mediDataInvoice([
        'care_setting' => 'stationary', 'tariff_system' => 'swissdrg', 'services' => [],
        'drg' => ['code' => 'H08B', 'cost_weight' => 0.87, 'base_rate' => 10500.0],
    ]));

    expect($drg)->toContain('code="H08B"')->toContain('cost_weight="0.870"')->toContain('amount="9135.00"')->toContain('place="hospital"');
});

test('the Sistema TS payload reports the traceable health expense, or only the opposition when the patient opposes', function (): void {
    $base = [
        'owner_vat_number' => 'IT01234567897', 'owner_tax_code' => 'RSSMRA70A01H501S', 'document_number' => 'F-2027-10', 'document_date' => '2027-03-02', 'payment_date' => '2027-03-05',
        'payment_traceable' => true, 'patient_tax_code' => 'BNCLRA85M41F205Z', 'patient_opposition' => false, 'flag_operation' => 'I',
        'expenses' => [['expense_type' => 'SR', 'amount' => 770.0, 'vat_rate' => 0.0, 'vat_nature' => 'N4']],
    ];

    $xml = (new SistemaTsPayloadBuilder)->generate($base);
    $document = new DOMDocument;
    expect($document->loadXML($xml))->toBeTrue();
    $xpath = new DOMXPath($document);

    expect($xpath->evaluate('string(//cfCittadino)'))->toBe('BNCLRA85M41F205Z')
        ->and($xpath->evaluate('string(//voceSpesa/tipoSpesa)'))->toBe('SR')
        ->and($xpath->evaluate('string(//voceSpesa/importo)'))->toBe('770.00')
        ->and($xpath->evaluate('string(//voceSpesa/naturaIVA)'))->toBe('N4')
        ->and($xpath->evaluate('string(//pagamentoTracciato)'))->toBe('SI');

    $opposed = (new SistemaTsPayloadBuilder)->generate(['patient_opposition' => true, 'payment_traceable' => false] + $base);

    expect($opposed)->not->toContain('cfCittadino')->toContain('<opposizione>1</opposizione>')->toContain('<pagamentoTracciato>NO</pagamentoTracciato>');
});

test('the SDO / ASA flow has a header, one pipe separated record per episode and a trailer with the count and the total', function (): void {
    $flow = (new SdoAsaFlowBuilder)->generate([
        'structure_code' => '030123', 'flow_kind' => 'asa', 'period' => '2027-03',
        'episodes' => [
            ['episode_code' => 'SRG-2027-AAAAA', 'patient_hash' => 'abcd1234abcd1234', 'admission_date' => '2027-03-02', 'discharge_date' => '2027-03-02', 'regime' => 'AMB', 'diagnosis_code' => '550.90', 'procedure_code' => '53.00', 'tariff_code' => '53.00', 'amount' => 1250.0, 'private_practice' => true, 'convention' => 'FASI'],
            ['episode_code' => 'SRG-2027-BBBBB', 'patient_hash' => 'ffff0000ffff0000', 'admission_date' => '2027-03-03', 'discharge_date' => '2027-03-03', 'regime' => 'AMB', 'diagnosis_code' => null, 'procedure_code' => '13.41', 'tariff_code' => '13.41', 'amount' => 1180.5, 'private_practice' => false, 'convention' => null],
        ],
    ]);

    $lines = explode("\n", trim($flow));

    expect($lines)->toHaveCount(4)
        ->and($lines[0])->toBe('H|030123|ASA|2027-03')
        ->and($lines[1])->toStartWith('D|SRG-2027-AAAAA|abcd1234abcd1234|2027-03-02|2027-03-02|AMB|550.90|53.00|53.00|1250.00|LP|FASI')
        ->and($lines[2])->toEndWith('|1180.50|SSN|')
        ->and($lines[3])->toBe('T|2|2430.50');
});

test('a separator inside a value cannot break a record of the flow', function (): void {
    $flow = (new SdoAsaFlowBuilder)->generate([
        'structure_code' => '03|01', 'flow_kind' => 'sdo', 'period' => '2027-03',
        'episodes' => [['episode_code' => "A|B\nC", 'patient_hash' => 'h', 'admission_date' => '2027-03-02', 'discharge_date' => '2027-03-04', 'regime' => 'DH', 'diagnosis_code' => null, 'procedure_code' => 'X', 'tariff_code' => null, 'amount' => 10.0, 'private_practice' => true, 'convention' => null]],
    ]);

    expect(explode("\n", trim($flow)))->toHaveCount(3)->and($flow)->toContain('H|03 01|SDO|2027-03');
});
