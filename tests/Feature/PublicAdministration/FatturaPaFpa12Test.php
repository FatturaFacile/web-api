<?php

declare(strict_types=1);

use App\Models\Invoice;
use App\Services\Invoicing\InvoiceService;
use App\Services\ItalianSdi\FatturaPaBuilderService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SDI\Services\FatturaPaSchemaValidator;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this, signIn: false);
    $this->pa = paxContact($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

function paxXml(Invoice $invoice): string
{
    $xml = app(FatturaPaBuilderService::class)->buildFatturaPaXml($invoice->load(['tenant', 'contact.addresses', 'items', 'declarationOfIntent']), '0000A');

    expect(app(FatturaPaSchemaValidator::class)->errors($xml))->toBe([]);

    return $xml;
}

it('addresses a public administration as FPA12 with the six character office code and validates against the schema', function (): void {
    $xml = paxXml(paxInvoice($this->pa));

    expect($xml)->toContain('versione="FPA12"')
        ->toContain('<FormatoTrasmissione>FPA12</FormatoTrasmissione>')
        ->toContain('<CodiceDestinatario>UFABCD</CodiceDestinatario>')
        ->and($xml)->toMatch('#<CodiceDestinatario>[A-Z0-9]{6}</CodiceDestinatario>#');
});

it('keeps a private customer on FPR12 without any public administration block', function (): void {
    $private = paxContact($this->tenant, ['company_name' => 'Bianchi SpA', 'vat_number' => '01234567897', 'sdi_code' => 'ABC1234']);
    $xml = paxXml(paxInvoice($private));

    expect($xml)->toContain('versione="FPR12"')
        ->toContain('<CodiceDestinatario>ABC1234</CodiceDestinatario>')
        ->not->toContain('<DatiOrdineAcquisto>')
        ->not->toContain('<DatiContratto>')
        ->not->toContain('<CodiceCIG>')
        ->not->toContain('<CodiceCUP>');
});

it('writes the CIG and the CUP of the header in the block chosen on the invoice', function (string $block, string $element): void {
    $invoice = paxInvoice($this->pa, [
        'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP, 'pa_reference_block' => $block, 'pa_reference_id' => 'ORD-77', 'pa_reference_date' => '2027-02-10',
    ]);
    $xml = paxXml($invoice);

    expect($xml)->toContain("<{$element}>")
        ->toContain('<IdDocumento>ORD-77</IdDocumento>')
        ->toContain('<Data>2027-02-10</Data>')
        ->toContain('<CodiceCUP>'.PAX_CUP.'</CodiceCUP>')
        ->toContain('<CodiceCIG>'.PAX_CIG.'</CodiceCIG>')
        ->and(substr_count($xml, "<{$element}>"))->toBe(1);
})->with([
    'purchase order' => ['order', 'DatiOrdineAcquisto'],
    'contract' => ['contract', 'DatiContratto'],
    'convention' => ['convention', 'DatiConvenzione'],
    'receipt' => ['receipt', 'DatiRicezione'],
]);

it('does not repeat the line references when every line shares the header codes', function (): void {
    $xml = paxXml(paxInvoice(
        $this->pa,
        ['pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP, 'pa_reference_block' => 'order', 'pa_reference_id' => 'ORD-77', 'total_net' => 200, 'total_tax' => 44, 'total_gross' => 244],
        [[], []],
    ));

    expect(substr_count($xml, '<DatiOrdineAcquisto>'))->toBe(1)
        ->and($xml)->not->toContain('<RiferimentoNumeroLinea>');
});

it('uses the contract block and the CIG as the document identifier when the invoice states no reference', function (): void {
    $xml = paxXml(paxInvoice($this->pa, ['pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP]));

    expect($xml)->toContain('<DatiContratto>')->toContain('<IdDocumento>'.PAX_CIG.'</IdDocumento>');
});

it('writes the references before the linked invoice of a credit note to a public administration, as the schema requires', function (): void {
    $invoice = paxInvoice($this->pa, [
        'document_type' => 'TD04', 'linked_document_number' => 'INV-2027-0001', 'linked_document_date' => '2027-02-01',
        'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP, 'pa_reference_block' => 'order', 'pa_reference_id' => 'ORD-77',
    ]);
    $xml = paxXml($invoice);

    expect($xml)->toContain('<TipoDocumento>TD04</TipoDocumento>')
        ->toContain('<DatiFattureCollegate>')
        ->and(strpos($xml, '<DatiOrdineAcquisto>'))->toBeLessThan(strpos($xml, '<DatiFattureCollegate>'));
});

it('writes one block per group of lines when the CIG and CUP differ between lines', function (): void {
    $invoice = paxInvoice(
        $this->pa,
        ['pa_reference_block' => 'order', 'pa_reference_id' => 'ORD-5', 'total_net' => 200, 'total_tax' => 44, 'total_gross' => 244],
        [['pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP], ['pa_cig' => PAX_CIG_2, 'pa_cup' => PAX_CUP_2]],
    );
    $xml = paxXml($invoice);

    expect(substr_count($xml, '<DatiOrdineAcquisto>'))->toBe(2)
        ->and($xml)->toContain('<RiferimentoNumeroLinea>1</RiferimentoNumeroLinea>')
        ->toContain('<RiferimentoNumeroLinea>2</RiferimentoNumeroLinea>')
        ->toContain('<CodiceCIG>'.PAX_CIG.'</CodiceCIG>')
        ->toContain('<CodiceCIG>'.PAX_CIG_2.'</CodiceCIG>')
        ->toContain('<CodiceCUP>'.PAX_CUP_2.'</CodiceCUP>')
        ->and(strpos($xml, '<CodiceCIG>'.PAX_CIG.'</CodiceCIG>'))->toBeLessThan(strpos($xml, '<CodiceCIG>'.PAX_CIG_2.'</CodiceCIG>'));
});

it('writes the order of an NSO invoice with the triplet, the NSO line of each line and its commessa', function (): void {
    ['order' => $order, 'lines' => $lines] = paxNsoOrder();
    $invoice = paxInvoice(
        $this->pa,
        ['nso_order_id' => $order->id, 'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP, 'total_net' => 200, 'total_tax' => 44, 'total_gross' => 244],
        [['nso_order_line_id' => $lines[0]->id], ['nso_order_line_id' => $lines[1]->id]],
    );
    $xml = paxXml($invoice);

    expect(substr_count($xml, '<DatiOrdineAcquisto>'))->toBe(2)
        ->and(substr_count($xml, '<IdDocumento>ORD-9001</IdDocumento>'))->toBe(2)
        ->and(substr_count($xml, '<Data>2027-03-10</Data>'))->toBe(2)
        ->and($xml)->toContain('<NumItem>10</NumItem>')
        ->toContain('<NumItem>20</NumItem>')
        ->and(substr_count($xml, '<CodiceCommessaConvenzione>#COM-2027#</CodiceCommessaConvenzione>'))->toBe(2)
        ->and(substr_count($xml, '<CodiceCUP>'.PAX_CUP.'</CodiceCUP>'))->toBe(2)
        ->and(substr_count($xml, '<CodiceCIG>'.PAX_CIG.'</CodiceCIG>'))->toBe(2)
        ->and($xml)->toContain('<RiferimentoNumeroLinea>1</RiferimentoNumeroLinea>')->toContain('<RiferimentoNumeroLinea>2</RiferimentoNumeroLinea>')
        ->and(strpos($xml, '<NumItem>10</NumItem>'))->toBeLessThan(strpos($xml, '<NumItem>20</NumItem>'));
});

it('delimits the endpoint of the buyer as the agreement code when the NSO order states no commessa', function (): void {
    ['order' => $order, 'lines' => $lines] = paxNsoOrder(['agreement_code' => null]);
    $xml = paxXml(paxInvoice($this->pa, ['nso_order_id' => $order->id, 'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP], [['nso_order_line_id' => $lines[0]->id]]));

    expect($xml)->toContain('<CodiceCommessaConvenzione>#0201:UFABCD#</CodiceCommessaConvenzione>');
});

it('lets a block given by hand in sdi_extra win over the planned one', function (): void {
    $manual = ['RiferimentoNumeroLinea' => [1], 'IdDocumento' => 'MANUAL-1', 'Data' => '2027-01-05', 'CodiceCUP' => PAX_CUP, 'CodiceCIG' => PAX_CIG];
    $invoice = paxInvoice($this->pa, [
        'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP, 'pa_reference_block' => 'order', 'pa_reference_id' => 'AUTO-1',
        'sdi_extra' => ['FatturaElettronicaBody' => ['DatiGenerali' => ['DatiOrdineAcquisto' => [$manual]]]],
    ]);
    $xml = paxXml($invoice);

    expect($xml)->toContain('<IdDocumento>MANUAL-1</IdDocumento>')->not->toContain('AUTO-1')
        ->and(substr_count($xml, '<DatiOrdineAcquisto>'))->toBe(1);
});

it('splits the payment of a sale to a public administration: VAT collected by the buyer, not paid to the supplier', function (): void {
    $invoice = app(InvoiceService::class)->createInvoice([
        'contact_id' => $this->pa->id,
        'invoice_type' => 'sdi_electronic',
        'date' => '2027-03-01',
        'currency' => 'EUR',
        'jurisdiction' => 'IT',
        'pa_cig' => PAX_CIG,
        'pa_cup' => PAX_CUP,
        'items' => [['description' => 'Service', 'quantity' => 1, 'unit_price' => 1000, 'tax_rate' => 22]],
    ]);
    $xml = paxXml($invoice);

    expect($invoice->split_payment)->toBeTrue()
        ->and((float) $invoice->total_tax)->toBe(220.0)
        ->and($invoice->amountDue())->toBe('1000.00')
        ->and($xml)->toContain('<EsigibilitaIVA>S</EsigibilitaIVA>')
        ->toContain('<ImportoTotaleDocumento>1220.00</ImportoTotaleDocumento>')
        ->toContain('<ImportoPagamento>1000.00</ImportoPagamento>')
        ->toContain('<CodiceCIG>'.PAX_CIG.'</CodiceCIG>');
});

it('pays net of the split payment VAT and of the withholding tax, with the pension fund, and stays valid against the schema', function (): void {
    $invoice = app(InvoiceService::class)->createInvoice([
        'contact_id' => $this->pa->id,
        'invoice_type' => 'sdi_electronic',
        'date' => '2027-03-01',
        'currency' => 'EUR',
        'jurisdiction' => 'IT',
        'split_payment' => true,
        'fund_enabled' => true, 'fund_type' => 'TC22', 'fund_percent' => 4,
        'withholding_tax_enabled' => true, 'withholding_tax_percent' => 20, 'fund_subject_to_withholding' => true,
        'pa_cig' => PAX_CIG,
        'pa_cup' => PAX_CUP,
        'items' => [['description' => 'Service', 'quantity' => 1, 'unit_price' => 1000, 'tax_rate' => 22]],
    ]);
    $xml = paxXml($invoice);

    // 1000 + 40 fund + 228.80 VAT = 1268.80; withholding 208.00; the buyer pays the VAT of 228.80 to the tax authority.
    expect($invoice->amountDue())->toBe('832.00')
        ->and($xml)->toContain('<TipoCassa>TC22</TipoCassa>')
        ->toContain('<DatiRitenuta>')
        ->toContain('<EsigibilitaIVA>S</EsigibilitaIVA>')
        ->toContain('<ImportoPagamento>832.00</ImportoPagamento>')
        ->toContain('<CodiceCIG>'.PAX_CIG.'</CodiceCIG>');
});

it('keeps an invoice to a public administration with withholding tax and virtual stamp duty valid against the schema', function (): void {
    $invoice = paxInvoice($this->pa, [
        'split_payment' => true,
        'withholding_tax_enabled' => true, 'withholding_tax_percent' => 20, 'withholding_tax_amount' => 20,
        'stamp_duty_applied' => true, 'stamp_duty_amount' => 2,
        'pa_cig' => PAX_CIG, 'pa_cup' => PAX_CUP,
    ]);
    $xml = paxXml($invoice);

    expect($xml)->toContain('<DatiRitenuta>')->toContain('<DatiBollo>')->toContain('<EsigibilitaIVA>S</EsigibilitaIVA>')->toContain('<CodiceCIG>'.PAX_CIG.'</CodiceCIG>');
});
