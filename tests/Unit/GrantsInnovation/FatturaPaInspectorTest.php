<?php

declare(strict_types=1);

use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\FatturaPaInspector;
use Modules\GrantsInnovation\Domain\Services\RegularizationPlanner;

const GR_CUP = 'J12F24000010001';
const GR_CLAUSE = "Bene agevolato ai sensi dell'art. 38 D.L. 19/2024 (Piano Transizione 5.0)";

/**
 * A FatturaPA with the nodes the inspector reads.
 *
 * @param  array{cup?: string|null, causale?: string|null, gestionali?: string|null, descrizione?: string|null}  $parts
 */
function grUnitInvoiceXml(array $parts = []): string
{
    $cup = array_key_exists('cup', $parts) ? $parts['cup'] : GR_CUP;
    $causale = array_key_exists('causale', $parts) ? $parts['causale'] : GR_CLAUSE;
    $cupNode = $cup === null ? '' : "<DatiOrdineAcquisto><IdDocumento>PO-1</IdDocumento><CodiceCUP>{$cup}</CodiceCUP></DatiOrdineAcquisto>";
    $causaleNode = $causale === null ? '' : '<Causale>'.htmlspecialchars($causale, ENT_XML1).'</Causale>';
    $gestionali = isset($parts['gestionali']) ? '<AltriDatiGestionali><TipoDato>NOTE</TipoDato><RiferimentoTesto>'.htmlspecialchars($parts['gestionali'], ENT_XML1).'</RiferimentoTesto></AltriDatiGestionali>' : '';
    $descrizione = $parts['descrizione'] ?? 'Linea di confezionamento';

    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<p:FatturaElettronica xmlns:p="http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2" versione="FPR12">
  <FatturaElettronicaHeader>
    <CedentePrestatore><DatiAnagrafici><Anagrafica><Denominazione>Acme Macchine Srl</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore>
  </FatturaElettronicaHeader>
  <FatturaElettronicaBody>
    <DatiGenerali>
      <DatiGeneraliDocumento><TipoDocumento>TD01</TipoDocumento><Numero>FT-2026/18</Numero>{$causaleNode}</DatiGeneraliDocumento>
      {$cupNode}
    </DatiGenerali>
    <DatiBeniServizi><DettaglioLinee><NumeroLinea>1</NumeroLinea><Descrizione>{$descrizione}</Descrizione>{$gestionali}</DettaglioLinee></DatiBeniServizi>
  </FatturaElettronicaBody>
</p:FatturaElettronica>
XML;
}

test('an invoice with the CUP and the statutory clause is compliant', function (): void {
    $result = (new FatturaPaInspector)->inspect(grUnitInvoiceXml(), GR_CUP, GR_CLAUSE);

    expect($result['cup_found'])->toBeTrue()
        ->and($result['clause_found'])->toBeTrue()
        ->and($result['invoice_number'])->toBe('FT-2026/18')
        ->and($result['supplier_name'])->toBe('Acme Macchine Srl')
        ->and(ComplianceStatus::fromFindings($result['cup_found'], $result['clause_found']))->toBe(ComplianceStatus::Compliant);

    $fields = array_column($result['matched_fields'], 'matched', 'field');
    expect($fields['DatiOrdineAcquisto/CodiceCUP'])->toBeTrue()->and($fields['DatiGeneraliDocumento/Causale'])->toBeTrue();
    expect($result['snippet'])->toContain('CodiceCUP')->toContain('Causale');
});

test('a missing CUP, a missing clause and both are told apart', function (): void {
    $inspector = new FatturaPaInspector;

    $noCup = $inspector->inspect(grUnitInvoiceXml(['cup' => null]), GR_CUP, GR_CLAUSE);
    $noClause = $inspector->inspect(grUnitInvoiceXml(['causale' => 'Fornitura macchinario']), GR_CUP, GR_CLAUSE);
    $neither = $inspector->inspect(grUnitInvoiceXml(['cup' => null, 'causale' => null]), GR_CUP, GR_CLAUSE);

    expect(ComplianceStatus::fromFindings($noCup['cup_found'], $noCup['clause_found']))->toBe(ComplianceStatus::MissingCup)
        ->and(ComplianceStatus::fromFindings($noClause['cup_found'], $noClause['clause_found']))->toBe(ComplianceStatus::MissingClause)
        ->and(ComplianceStatus::fromFindings($neither['cup_found'], $neither['clause_found']))->toBe(ComplianceStatus::MissingBoth);
});

test('a different CUP is not a match but is still listed with the value found', function (): void {
    $result = (new FatturaPaInspector)->inspect(grUnitInvoiceXml(['cup' => 'J99X00000000001']), GR_CUP, GR_CLAUSE);

    expect($result['cup_found'])->toBeFalse();
    $cup = collect($result['matched_fields'])->firstWhere('field', 'DatiOrdineAcquisto/CodiceCUP');
    expect($cup)->toMatchArray(['value' => 'J99X00000000001', 'matched' => false]);
});

test('the CUP is compared without case, spaces or punctuation', function (): void {
    $result = (new FatturaPaInspector)->inspect(grUnitInvoiceXml(['cup' => 'j12f 2400-0010001']), GR_CUP, GR_CLAUSE);

    expect($result['cup_found'])->toBeTrue();
});

test('the statutory clause is found in the AltriDatiGestionali and in the line description too', function (): void {
    $inspector = new FatturaPaInspector;

    $gestionali = $inspector->inspect(grUnitInvoiceXml(['causale' => null, 'gestionali' => GR_CLAUSE]), GR_CUP, GR_CLAUSE);
    $description = $inspector->inspect(grUnitInvoiceXml(['causale' => null, 'descrizione' => 'Linea. '.GR_CLAUSE]), GR_CUP, GR_CLAUSE);

    expect($gestionali['clause_found'])->toBeTrue()->and($description['clause_found'])->toBeTrue();
});

test('abbreviated and reordered wording still carries the statutory references', function (): void {
    $inspector = new FatturaPaInspector;

    foreach ([
        'Piano Transizione 5.0 - D.L. n. 19/2024 art. 38',
        'Acquisto agevolato ex art. 38 decreto-legge 19/2024',
        'ART 38 DL 19/2024',
    ] as $causale) {
        $result = $inspector->inspect(grUnitInvoiceXml(['causale' => $causale]), GR_CUP, GR_CLAUSE);

        expect($result['clause_found'])->toBeTrue($causale);
    }
});

test('a wording that misses one of the references is not accepted', function (): void {
    $inspector = new FatturaPaInspector;

    expect($inspector->inspect(grUnitInvoiceXml(['causale' => 'Bene agevolato art. 38']), GR_CUP, GR_CLAUSE)['clause_found'])->toBeFalse()
        ->and($inspector->inspect(grUnitInvoiceXml(['causale' => 'D.L. 19/2024']), GR_CUP, GR_CLAUSE)['clause_found'])->toBeFalse();
});

test('the references of a wording are the article, the decree-law, the law and the Nuova Sabatini', function (): void {
    $inspector = new FatturaPaInspector;

    expect($inspector->references('Art. 38 D.L. 19/2024'))->toBe(['art 38', 'dl 19 2024'])
        ->and($inspector->references('Legge 178/2020 e L. 160/2019'))->toBe(['l 178 2020', 'l 160 2019'])
        ->and($inspector->references('Nuova Sabatini, art. 2 D.L. 69/2013'))->toBe(['art 2', 'dl 69 2013', 'nuova sabatini'])
        ->and($inspector->references('Fornitura generica'))->toBe([]);
});

test('the normalisation drops dots, filler words and separators', function (): void {
    $inspector = new FatturaPaInspector;

    expect($inspector->normalize("dell'Art. 38 del D.L. n. 19/2024"))->toBe('art 38 dl 19 2024')
        ->and($inspector->normalize('Decreto-legge 19/2024'))->toBe('dl 19 2024')
        ->and($inspector->normalize('Legge 178/2020'))->toBe('l 178 2020');
});

test('without a CUP or a clause to expect nothing is required', function (): void {
    $result = (new FatturaPaInspector)->inspect(grUnitInvoiceXml(['cup' => null, 'causale' => null]), null, null);

    expect($result['cup_found'])->toBeTrue()->and($result['clause_found'])->toBeTrue();
});

test('an XML that cannot be read is refused', function (): void {
    $inspector = new FatturaPaInspector;

    expect(fn () => $inspector->inspect('', GR_CUP, GR_CLAUSE))->toThrow(GrantsDomainException::class)
        ->and(fn () => $inspector->inspect('<broken', GR_CUP, GR_CLAUSE))->toThrow(GrantsDomainException::class);
});

test('only the open anomalies block the dossier closure', function (): void {
    expect(ComplianceStatus::MissingCup->isOpen())->toBeTrue()
        ->and(ComplianceStatus::MissingClause->isOpen())->toBeTrue()
        ->and(ComplianceStatus::MissingBoth->isOpen())->toBeTrue()
        ->and(ComplianceStatus::Compliant->isOpen())->toBeFalse()
        ->and(ComplianceStatus::Regularized->isOpen())->toBeFalse();
});

test('the regularisation plan names the values the corrective document must carry', function (): void {
    $planner = new RegularizationPlanner;

    $both = $planner->plan(ComplianceStatus::MissingBoth, 'TD20', GR_CUP, GR_CLAUSE);
    $cupOnly = $planner->plan(ComplianceStatus::MissingCup, 'supplier_integration', GR_CUP, GR_CLAUSE);
    $note = $planner->plan(ComplianceStatus::MissingClause, 'credit_debit_note', GR_CUP, GR_CLAUSE);

    expect($both['draft'])->toBe(['cup' => GR_CUP, 'causale' => GR_CLAUSE])
        ->and($both['steps'])->toContain('prepare_td20', 'send_to_sdi')
        ->and($cupOnly['draft'])->toBe(['cup' => GR_CUP, 'causale' => null])
        ->and($cupOnly['steps'])->toContain('request_integration')
        ->and($note['draft'])->toBe(['cup' => null, 'causale' => GR_CLAUSE])
        ->and($note['steps'])->toContain('request_credit_note', 'request_reissue');
});

test('a compliant invoice or an unknown document type cannot be regularised', function (): void {
    $planner = new RegularizationPlanner;

    expect(fn () => $planner->plan(ComplianceStatus::Compliant, 'TD20', GR_CUP, GR_CLAUSE))->toThrow(GrantsDomainException::class)
        ->and(fn () => $planner->plan(ComplianceStatus::MissingCup, 'TD99', GR_CUP, GR_CLAUSE))->toThrow(GrantsDomainException::class);
});
