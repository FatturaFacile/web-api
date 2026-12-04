<?php

declare(strict_types=1);

use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Enums\MandateSequenceType;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;
use Modules\CollectionRemittances\Domain\Enums\SchemeType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Domain\Services\AssifactCessionXml;
use Modules\CollectionRemittances\Domain\Services\CbiRiBaFile;
use Modules\CollectionRemittances\Domain\Services\FatturaPaCessionNotice;
use Modules\CollectionRemittances\Domain\Services\Iso20022ReturnParser;
use Modules\CollectionRemittances\Domain\Services\LsvBddFile;
use Modules\CollectionRemittances\Domain\Services\Pain008File;
use Modules\CollectionRemittances\Domain\Services\SwissCessionBordereau;
use Modules\CollectionRemittances\Domain\Strategies\ChLsvPlusBddFactoringStrategy;
use Modules\CollectionRemittances\Domain\Strategies\ItCbiRiBaSepaSddAssifactStrategy;

require_once __DIR__.'/CollectionFixtures.php';

/** The rows of a generated flat file (no trim: the records start with a filler blank). */
function crRows(string $file): array
{
    return preg_split('/\r\n/', rtrim($file, "\r\n")) ?: [];
}

test('the CBI Ri.Ba. file has the IB header, the records of every receipt and the EF footer, all of 120 characters', function (): void {
    $file = (new CbiRiBaFile)->generate(crContext(), [crLine(), crLine(['endToEndId' => '0007000002', 'amount' => '250.50', 'invoiceReference' => 'FT-2'])]);
    $rows = crRows($file);
    $types = array_map(static fn (string $row): string => substr($row, 1, 2), $rows);

    expect($types)->toBe(['IB', '14', '20', '30', '40', '50', '51', '70', '14', '20', '30', '40', '50', '51', '70', 'EF'])
        ->and(array_unique(array_map('strlen', $rows)))->toBe([120])
        ->and((new CbiRiBaFile)->validate($file))->toBe([]);
});

test('the Ri.Ba. receipt record carries the due date, the amount in cents, the bank coordinates and the receipt number', function (): void {
    $rows = crRows((new CbiRiBaFile)->generate(crContext(), [crLine(['amount' => '250.50'])]));

    expect(substr($rows[1], 22, 6))->toBe('100427')
        ->and(substr($rows[1], 28, 5))->toBe('30000')
        ->and(substr($rows[1], 33, 13))->toBe('0000000025050')
        ->and(substr($rows[1], 47, 5))->toBe('05428')
        ->and(substr($rows[1], 69, 5))->toBe('05428')
        ->and(substr($rows[1], 74, 5))->toBe('11101')
        ->and(trim(substr($rows[3], 10, 30)))->toBe('ROSSI MARIO SNC')
        ->and(trim(substr($rows[3], 40, 16)))->toBe('RSSMRA80A01H501U')
        ->and(substr($rows[6], 10, 10))->toBe('0007000001')
        ->and((int) substr($rows[8], 67, 15))->toBe(25050);
});

test('a receipt without the bank coordinates of the debtor is refused', function (): void {
    expect(fn () => (new CbiRiBaFile)->generate(crContext(), [crLine(['debtorAbi' => null, 'debtorCab' => null])]))->toThrow(CollectionException::class);
});

test('the validator flags a footer that does not match the receipts', function (): void {
    $file = (new CbiRiBaFile)->generate(crContext(), [crLine()]);
    // The footer total (positions 68-82) is changed to a different amount.
    $broken = (string) preg_replace('/^( EF.{64})\d{15}/m', '${1}000000000099999', $file);

    expect((new CbiRiBaFile)->validate($broken))->toContain('total_mismatch');
});

test('the CBI unpaid flow is parsed into returns with the ISO equivalent of the causale', function (): void {
    $file = (new CbiRiBaFile)->generate(crContext(), [crLine(), crLine(['endToEndId' => '0007000002', 'amount' => '250.50'])]);
    // The unpaid reason sits in positions 31-32 of record 14: 01 = insufficient funds, 02 = closed account.
    $flow = preg_replace_callback('/^( 14.{25})30000/m', static function (array $match) use (&$count): string {
        $count = ($count ?? 0) + 1;

        return $match[1].($count === 1 ? '30010' : '30020');
    }, $file);

    $returns = (new CbiRiBaFile)->parseReturns((string) $flow);

    expect($returns)->toHaveCount(2)
        ->and($returns[0]->endToEndId)->toBe('0007000001')
        ->and($returns[0]->reasonCode)->toBe('AM04')
        ->and($returns[0]->reasonSource)->toBe('CBI')
        ->and($returns[0]->returnType)->toBe(ReturnType::UNPAID_RIBA)
        ->and($returns[0]->amount)->toBe('100.00')
        ->and($returns[1]->endToEndId)->toBe('0007000002')
        ->and($returns[1]->reasonCode)->toBe('AC04')
        ->and($returns[1]->amount)->toBe('250.50');
});

test('pain.008 groups the transactions by local instrument and sequence type in both versions', function (string $version, string $bicElement): void {
    $lines = [
        crSddLine(['endToEndId' => 'E1']),
        crSddLine(['endToEndId' => 'E2', 'sequenceType' => MandateSequenceType::RCUR, 'mandateReference' => 'UMR-2']),
        crSddLine(['endToEndId' => 'E3', 'sequenceType' => MandateSequenceType::RCUR, 'scheme' => SchemeType::SEPA_SDD_B2B, 'mandateReference' => 'UMR-3', 'amount' => '50.00']),
    ];
    $xml = (new Pain008File)->generate(crContext(BatchType::SEPA_SDD_PAIN_008, ['pain008Version' => $version]), $lines);

    $document = new DOMDocument;
    $document->loadXML($xml);
    $xpath = new DOMXPath($document);
    $xpath->registerNamespace('p', 'urn:iso:std:iso:20022:tech:xsd:pain.008.'.$version);

    expect($document->documentElement?->namespaceURI)->toBe('urn:iso:std:iso:20022:tech:xsd:pain.008.'.$version)
        ->and($xpath->evaluate('string(//p:GrpHdr/p:NbOfTxs)'))->toBe('3')
        ->and($xpath->evaluate('string(//p:GrpHdr/p:CtrlSum)'))->toBe('250.00')
        ->and($xpath->query('//p:PmtInf')->length)->toBe(3)
        ->and($xpath->query('//p:PmtInf[p:PmtTpInf/p:LclInstrm/p:Cd="B2B" and p:PmtTpInf/p:SeqTp="RCUR"]')->length)->toBe(1)
        ->and($xpath->query('//p:PmtInf[p:PmtTpInf/p:LclInstrm/p:Cd="CORE" and p:PmtTpInf/p:SeqTp="FRST"]')->length)->toBe(1)
        ->and($xpath->evaluate('string(//p:DrctDbtTxInf[p:PmtId/p:EndToEndId="E1"]/p:DrctDbtTx/p:MndtRltdInf/p:MndtId)'))->toBe('UMR-2027-000001')
        ->and($xpath->evaluate('string(//p:DrctDbtTxInf[p:PmtId/p:EndToEndId="E1"]/p:DrctDbtTx/p:MndtRltdInf/p:DtOfSgntr)'))->toBe('2027-01-15')
        ->and($xpath->evaluate('string(//p:PmtInf/p:CdtrSchmeId//p:Othr/p:Id)'))->toBe('IT86ZZZ01234567890')
        ->and($xpath->query('//p:'.$bicElement)->length)->toBeGreaterThan(0)
        ->and($xpath->query('//p:'.($bicElement === 'BIC' ? 'BICFI' : 'BIC'))->length)->toBe(0);
})->with([['001.02', 'BIC'], ['001.08', 'BICFI']]);

test('pain.008 refuses a creditor identifier that is not valid, a non SEPA mandate and an incomplete mandate', function (): void {
    $context = crContext(BatchType::SEPA_SDD_PAIN_008);

    expect(fn () => (new Pain008File)->generate(crContext(BatchType::SEPA_SDD_PAIN_008, ['creditorIdentifier' => 'IT00ZZZ01234567890']), [crSddLine()]))->toThrow(CollectionException::class)
        ->and(fn () => (new Pain008File)->generate($context, [crSddLine(['scheme' => SchemeType::CH_LSV_PLUS])]))->toThrow(CollectionException::class)
        ->and(fn () => (new Pain008File)->generate($context, [crSddLine(['mandateReference' => null])]))->toThrow(CollectionException::class)
        ->and(fn () => (new Pain008File)->generate($context, [crSddLine(['debtorIban' => 'DE00123'])]))->toThrow(CollectionException::class)
        ->and(fn () => (new Pain008File)->generate($context, []))->toThrow(CollectionException::class);
});

test('the LSV+ file has a header, the transactions with a valid QR reference and a total that matches', function (): void {
    $context = crContext(BatchType::CH_LSV_PLUS, ['creditorIdentifier' => 'LSV12345', 'currency' => 'CHF', 'creditorIban' => CR_DEBTOR_IBAN_CH, 'creditorCountry' => 'CH']);
    $file = (new LsvBddFile)->generate($context, [crSwissLine(), crSwissLine(['endToEndId' => 'E2', 'amount' => '49.90'])]);
    $rows = crRows($file);

    expect($rows)->toHaveCount(4)
        ->and(array_unique(array_map('strlen', $rows)))->toBe([160])
        ->and(substr($rows[0], 0, 4))->toBe('HLSV')
        ->and(trim(substr($rows[0], 4, 10)))->toBe('LSV12345')
        ->and(substr($rows[0], 28, 3))->toBe('CHF')
        ->and((int) substr($rows[3], 7, 18))->toBe(14990)
        ->and((new LsvBddFile)->validate($file))->toBe([]);

    $bdd = (new LsvBddFile)->generate(crContext(BatchType::CH_POSTFINANCE_BDD, ['currency' => 'CHF', 'creditorIban' => CR_DEBTOR_IBAN_CH]), [crSwissLine(['scheme' => SchemeType::CH_POSTFINANCE_BDD])]);

    expect(substr(crRows($bdd)[0], 1, 3))->toBe('BDD');
});

test('the LSV+ file refuses a wrong QR reference, a non Swiss IBAN and an unsupported currency', function (): void {
    $context = crContext(BatchType::CH_LSV_PLUS, ['currency' => 'CHF']);

    expect(fn () => (new LsvBddFile)->generate($context, [crSwissLine(['qrrReference' => '210000000003139471430009018'])]))->toThrow(CollectionException::class)
        ->and(fn () => (new LsvBddFile)->generate($context, [crSwissLine(['debtorIban' => CR_DEBTOR_IBAN_DE])]))->toThrow(CollectionException::class)
        ->and(fn () => (new LsvBddFile)->generate(crContext(BatchType::CH_LSV_PLUS, ['currency' => 'USD']), [crSwissLine()]))->toThrow(CollectionException::class);
});

test('the LSV+ rejection file is parsed with the ISO equivalent of the code', function (): void {
    $context = crContext(BatchType::CH_LSV_PLUS, ['currency' => 'CHF', 'creditorIdentifier' => 'LSV12345']);
    $file = (new LsvBddFile)->generate($context, [crSwissLine()]);
    $rejection = preg_replace('/^(R.{152}).{2}/m', '${1}01', preg_replace('/^T/m', 'R', $file) ?? '');

    $returns = (new LsvBddFile)->parseReturns((string) $rejection);

    expect($returns)->toHaveCount(1)
        ->and($returns[0]->endToEndId)->toBe('B000007-0001-abcd1234')
        ->and($returns[0]->reasonCode)->toBe('AM04')
        ->and($returns[0]->reasonSource)->toBe('LSV')
        ->and($returns[0]->returnType)->toBe(ReturnType::CH_LSV_REJECTION)
        ->and($returns[0]->amount)->toBe('100.00');
});

test('camt.054 yields the returned debits with the reason, the original references and the bank charges and skips the collected ones', function (): void {
    $xml = <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.054.001.08">
  <BkToCstmrDbtCdtNtfctn><Ntfctn>
    <Ntry><Amt Ccy="EUR">100.00</Amt><Sts><Cd>BOOK</Cd></Sts>
      <BkTxCd><Domn><Cd>PMNT</Cd><Fmly><Cd>RDDT</Cd><SubFmlyCd>UPDD</SubFmlyCd></Fmly></Domn></BkTxCd>
      <NtryDtls><TxDtls>
        <Refs><EndToEndId>E2E1</EndToEndId><MndtId>UMR-1</MndtId></Refs>
        <Amt Ccy="EUR">100.00</Amt>
        <Chrgs><TtlChrgsAndTaxAmt Ccy="EUR">3.50</TtlChrgsAndTaxAmt></Chrgs>
        <RltdDts><IntrBkSttlmDt>2027-04-12</IntrBkSttlmDt></RltdDts>
        <RtrInf><Rsn><Cd>AM04</Cd></Rsn></RtrInf>
      </TxDtls></NtryDtls></Ntry>
    <Ntry><Amt Ccy="EUR">40.00</Amt><Sts><Cd>BOOK</Cd></Sts>
      <BkTxCd><Domn><Cd>PMNT</Cd><Fmly><Cd>RDDT</Cd><SubFmlyCd>PMDD</SubFmlyCd></Fmly></Domn></BkTxCd>
      <NtryDtls><TxDtls><Refs><EndToEndId>E2E2</EndToEndId></Refs><Amt Ccy="EUR">40.00</Amt></TxDtls></NtryDtls></Ntry>
    <Ntry><Amt Ccy="EUR">60.00</Amt><RvslInd>true</RvslInd>
      <NtryDtls><TxDtls><Refs><EndToEndId>E2E3</EndToEndId></Refs><Amt Ccy="EUR">60.00</Amt><RtrInf><Rsn><Cd>MD06</Cd></Rsn></RtrInf></TxDtls></NtryDtls></Ntry>
  </Ntfctn></BkToCstmrDbtCdtNtfctn>
</Document>
XML;

    $returns = (new Iso20022ReturnParser)->parse($xml);

    expect($returns)->toHaveCount(2)
        ->and($returns[0]->endToEndId)->toBe('E2E1')
        ->and($returns[0]->mandateId)->toBe('UMR-1')
        ->and($returns[0]->reasonCode)->toBe('AM04')
        ->and($returns[0]->rTransaction)->toBe(RTransaction::RETURN)
        ->and($returns[0]->bankCharges)->toBe('3.50')
        ->and($returns[0]->returnDate)->toBe('2027-04-12')
        ->and($returns[1]->endToEndId)->toBe('E2E3')
        ->and($returns[1]->reasonCode)->toBe('MD06')
        ->and($returns[1]->rTransaction)->toBe(RTransaction::REFUND);
});

test('pain.002 yields the rejected transactions only', function (): void {
    $xml = <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<Document xmlns="urn:iso:std:iso:20022:tech:xsd:pain.002.001.10">
  <CstmrPmtStsRpt><OrgnlPmtInfAndSts>
    <TxInfAndSts><OrgnlEndToEndId>E2E9</OrgnlEndToEndId><TxSts>RJCT</TxSts>
      <StsRsnInf><Rsn><Cd>MD01</Cd></Rsn></StsRsnInf>
      <OrgnlTxRef><Amt><InstdAmt Ccy="EUR">55.00</InstdAmt></Amt><ReqdColltnDt>2027-04-01</ReqdColltnDt><MndtRltdInf><MndtId>UMR-9</MndtId></MndtRltdInf></OrgnlTxRef></TxInfAndSts>
    <TxInfAndSts><OrgnlEndToEndId>E2E10</OrgnlEndToEndId><TxSts>ACCP</TxSts></TxInfAndSts>
  </OrgnlPmtInfAndSts></CstmrPmtStsRpt>
</Document>
XML;

    $returns = (new Iso20022ReturnParser)->parse($xml);

    expect($returns)->toHaveCount(1)
        ->and($returns[0]->endToEndId)->toBe('E2E9')
        ->and($returns[0]->rTransaction)->toBe(RTransaction::REJECT)
        ->and($returns[0]->reasonCode)->toBe('MD01')
        ->and($returns[0]->mandateId)->toBe('UMR-9')
        ->and($returns[0]->amount)->toBe('55.00');
});

test('a return file that is not XML or not a payment message is refused', function (): void {
    expect(fn () => (new Iso20022ReturnParser)->parse('not xml'))->toThrow(CollectionException::class)
        ->and(fn () => (new Iso20022ReturnParser)->parse('<Document><Other/></Document>'))->toThrow(CollectionException::class);
});

test('the Assifact flow lists the assignor, the factor and every assigned credit with the operation type', function (): void {
    $xml = (new AssifactCessionXml)->generate(crContext(BatchType::FACTORING_PRO_SOLVENDO), [crLine(), crLine(['invoiceReference' => 'FT-2', 'amount' => '75.00'])]);
    $document = new DOMDocument;
    $document->loadXML($xml);
    $xpath = new DOMXPath($document);

    expect($xpath->evaluate('string(//Testata/TipoOperazione)'))->toBe('PRO_SOLVENDO')
        ->and($xpath->evaluate('string(//Testata/ImportoTotaleCrediti)'))->toBe('175.00')
        ->and($xpath->evaluate('string(//Cessionario/Denominazione)'))->toBe('Factor Spa')
        ->and($xpath->query('//Crediti/Credito')->length)->toBe(2)
        ->and($xpath->evaluate('string(//Credito[2]/Fattura/Numero)'))->toBe('FT-2');

    $advance = (new AssifactCessionXml)->generate(crContext(BatchType::INVOICE_ADVANCE_SBF), [crLine()]);

    expect($advance)->toContain('<TipoOperazione>ANTICIPO_FATTURE</TipoOperazione>');
});

test('the FatturaPA cession notice names the factor as beneficiary with its IBAN and the due date of every invoice', function (): void {
    $xml = (new FatturaPaCessionNotice)->generate(crContext(BatchType::FACTORING_PRO_SOLUTO), [crLine()]);

    expect($xml)->toContain('<Beneficiario>Factor Spa</Beneficiario>')
        ->and($xml)->toContain('<IBAN>IT60X0542811101000000123456</IBAN>')
        ->and($xml)->toContain('<DataScadenzaPagamento>2027-04-10</DataScadenzaPagamento>')
        ->and($xml)->toContain('<TerzoIntermediarioSoggettoEmittente>');
});

test('the Swiss bordereau states the recourse of the type and the debtor notice of Art. 167 CO', function (): void {
    $withRecourse = (new SwissCessionBordereau)->generate(crContext(BatchType::FACTORING_PRO_SOLVENDO, ['creditorCountry' => 'CH']), [crLine()]);
    $without = (new SwissCessionBordereau)->generate(crContext(BatchType::FACTORING_PRO_SOLUTO, ['creditorCountry' => 'CH']), [crLine()]);

    expect($withRecourse)->toContain('Art. 171 para. 2 CO')->and($withRecourse)->toContain('Art. 167 CO')->and($withRecourse)->toContain('FT-2027-001')
        ->and($without)->toContain('No recourse')->and($without)->toContain('Art. 171 para. 1 CO');
});

test('the Italian strategy generates the Assifact flow and the FatturaPA notice for a factoring and the Swiss one the bordereau', function (): void {
    $italy = (new ItCbiRiBaSepaSddAssifactStrategy)->generate(crContext(BatchType::FACTORING_PRO_SOLUTO), [crLine()]);
    $swiss = (new ChLsvPlusBddFactoringStrategy)->generate(crContext(BatchType::FACTORING_PRO_SOLVENDO, ['creditorCountry' => 'CH']), [crLine()]);
    $riba = (new ItCbiRiBaSepaSddAssifactStrategy)->generate(crContext(BatchType::CBI_RIBA), [crLine()]);

    expect(array_map(static fn ($artifact): string => $artifact->kind, $italy))->toBe(['assifact', 'fatturapa_cession'])
        ->and(array_map(static fn ($artifact): string => $artifact->kind, $swiss))->toBe(['cession_bordereau'])
        ->and($riba[0]->kind)->toBe('main')
        ->and($riba[0]->fileName)->toBe('RIBA_000007.txt')
        ->and($riba[0]->sha256())->toBe(hash('sha256', $riba[0]->content));
});

test('the strategies list the line errors that keep a receivable out of the batch', function (): void {
    $italy = new ItCbiRiBaSepaSddAssifactStrategy;
    $swiss = new ChLsvPlusBddFactoringStrategy;

    expect($italy->lineErrors(BatchType::CBI_RIBA, crLine(['debtorAbi' => null])))->toContain('missing_debtor_bank_coordinates')
        ->and($italy->lineErrors(BatchType::CBI_RIBA, crLine()))->toBe([])
        ->and($italy->lineErrors(BatchType::SEPA_SDD_PAIN_008, crLine()))->toContain('scheme_not_sepa', 'missing_active_mandate')
        ->and($italy->lineErrors(BatchType::SEPA_SDD_PAIN_008, crSddLine()))->toBe([])
        ->and($swiss->lineErrors(BatchType::CH_LSV_PLUS, crSwissLine(['qrrReference' => null])))->toContain('invalid_qrr_reference')
        ->and($swiss->lineErrors(BatchType::CH_LSV_PLUS, crSwissLine()))->toBe([]);
});
