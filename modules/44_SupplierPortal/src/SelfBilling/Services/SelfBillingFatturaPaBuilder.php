<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Exceptions\BusinessRuleException;
use App\Services\ItalianSdi\FatturaPaOptionalBlocks;
use DOMDocument;
use DOMElement;
use Illuminate\Support\Collection;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\SDI\Services\FatturaPaSchemaValidator;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRunLine;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingParty;

/**
 * FatturaPA (schema v1.2.3, FPR12) of an Italian self-billed document: the company issues the invoice on behalf of the
 * supplier. The supplier is the CedentePrestatore, the company the CessionarioCommittente and the issuer
 * (SoggettoEmittente CC), TD01 or TD20 as the agreement states. It reuses the schema validator and the element ordering of
 * the invoicing pipeline, so a file that leaves here is one the SDI transmission accepts.
 */
final readonly class SelfBillingFatturaPaBuilder
{
    private const string NamespaceUri = 'http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2';

    public function __construct(private FatturaPaOptionalBlocks $optional, private FatturaPaSchemaValidator $validator) {}

    /**
     * @param  Collection<int, SelfBillingRunLine>  $lines
     *
     * @throws BusinessRuleException when master data is missing or the file does not validate against the schema
     */
    public function build(SelfBillingRun $run, SelfBillingAgreement $agreement, Collection $lines, SelfBillingParty $supplier, SelfBillingParty $company, string $progressive): string
    {
        $supplierVat = $this->vatCode($supplier->vatNumber, 'supplier_vat');
        $companyVat = $this->vatCode($company->vatNumber, 'company_vat');

        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $root = $dom->createElementNS(self::NamespaceUri, 'p:FatturaElettronica');
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:ds', 'http://www.w3.org/2000/09/xmldsig#');
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:xsi', 'http://www.w3.org/2001/XMLSchema-instance');
        $root->setAttribute('versione', 'FPR12');
        $dom->appendChild($root);

        $header = $dom->createElement('FatturaElettronicaHeader');
        $root->appendChild($header);
        $header->appendChild($this->transmission($dom, $company, $companyVat, $progressive));
        $header->appendChild($this->party($dom, 'CedentePrestatore', $supplier, $supplierVat, (string) ($agreement->supplier_fiscal_regime ?: config('self_billing.it.default_supplier_regime'))));
        $header->appendChild($this->party($dom, 'CessionarioCommittente', $company, $companyVat, null));
        $header->appendChild($this->text($dom, 'SoggettoEmittente', 'CC'));

        $body = $dom->createElement('FatturaElettronicaBody');
        $root->appendChild($body);
        $body->appendChild($this->generalData($dom, $run, $agreement, $lines));
        $body->appendChild($this->goodsAndServices($dom, $run, $agreement, $lines));
        $body->appendChild($this->payment($dom, $run, $supplier));

        $this->optional->sort($root);
        $xml = (string) $dom->saveXML();

        $errors = $this->validator->errors($xml);

        if ($errors !== []) {
            throw new BusinessRuleException(__('self_billing.errors.xml_invalid', ['errors' => implode(' | ', array_slice($errors, 0, 3))]));
        }

        return $xml;
    }

    private function transmission(DOMDocument $dom, SelfBillingParty $company, string $companyVat, string $progressive): DOMElement
    {
        $element = $dom->createElement('DatiTrasmissione');
        $transmitter = $dom->createElement('IdTrasmittente');
        $transmitter->appendChild($this->text($dom, 'IdPaese', 'IT'));
        $transmitter->appendChild($this->text($dom, 'IdCodice', $companyVat));
        $element->appendChild($transmitter);
        $element->appendChild($this->text($dom, 'ProgressivoInvio', $progressive));
        $element->appendChild($this->text($dom, 'FormatoTrasmissione', 'FPR12'));

        $code = strtoupper(trim((string) $company->sdiCode));
        $hasCode = preg_match('/^[A-Z0-9]{7}$/', $code) === 1 && $code !== '0000000';
        $element->appendChild($this->text($dom, 'CodiceDestinatario', $hasCode ? $code : '0000000'));

        if (! $hasCode && $company->pec !== null && trim($company->pec) !== '') {
            $element->appendChild($this->text($dom, 'PECDestinatario', trim($company->pec)));
        }

        return $element;
    }

    /**
     * CedentePrestatore (with the regime) or CessionarioCommittente (without).
     */
    private function party(DOMDocument $dom, string $tag, SelfBillingParty $party, string $vatCode, ?string $regime): DOMElement
    {
        $element = $dom->createElement($tag);
        $data = $dom->createElement('DatiAnagrafici');
        $identity = $dom->createElement('IdFiscaleIVA');
        $identity->appendChild($this->text($dom, 'IdPaese', $party->country));
        $identity->appendChild($this->text($dom, 'IdCodice', $vatCode));
        $data->appendChild($identity);

        if ($party->fiscalCode !== null) {
            $data->appendChild($this->text($dom, 'CodiceFiscale', strtoupper($party->fiscalCode)));
        }

        $registry = $dom->createElement('Anagrafica');

        if ($party->isPerson()) {
            $registry->appendChild($this->text($dom, 'Nome', (string) $party->firstName));
            $registry->appendChild($this->text($dom, 'Cognome', (string) $party->lastName));
        } else {
            $registry->appendChild($this->text($dom, 'Denominazione', $party->name));
        }

        $data->appendChild($registry);

        if ($regime !== null) {
            $data->appendChild($this->text($dom, 'RegimeFiscale', $regime));
        }

        $element->appendChild($data);
        $element->appendChild($this->seat($dom, $party));

        return $element;
    }

    private function seat(DOMDocument $dom, SelfBillingParty $party): DOMElement
    {
        foreach (['street' => $party->street, 'postal_code' => $party->postalCode, 'city' => $party->city] as $field => $value) {
            if ($value === null || trim($value) === '') {
                throw new BusinessRuleException(__('self_billing.errors.party_data_missing', ['party' => $party->name, 'field' => $field]));
            }
        }

        $italian = $party->country === 'IT';

        if ($italian && ($party->province === null || trim($party->province) === '')) {
            throw new BusinessRuleException(__('self_billing.errors.party_data_missing', ['party' => $party->name, 'field' => 'province']));
        }

        $seat = $dom->createElement('Sede');
        $seat->appendChild($this->text($dom, 'Indirizzo', (string) $party->street));
        $seat->appendChild($this->text($dom, 'CAP', $italian || preg_match('/^\d{5}$/', (string) $party->postalCode) === 1 ? (string) $party->postalCode : (string) config('fiscal_it.foreign_postal_code')));
        $seat->appendChild($this->text($dom, 'Comune', (string) $party->city));

        if ($italian) {
            $seat->appendChild($this->text($dom, 'Provincia', strtoupper(substr((string) $party->province, 0, 2))));
        }

        $seat->appendChild($this->text($dom, 'Nazione', $party->country));

        return $seat;
    }

    /**
     * @param  Collection<int, SelfBillingRunLine>  $lines
     */
    private function generalData(DOMDocument $dom, SelfBillingRun $run, SelfBillingAgreement $agreement, Collection $lines): DOMElement
    {
        $general = $dom->createElement('DatiGenerali');
        $document = $dom->createElement('DatiGeneraliDocumento');
        $document->appendChild($this->text($dom, 'TipoDocumento', (string) $run->document_type));
        $document->appendChild($this->text($dom, 'Divisa', $run->currency));
        $document->appendChild($this->text($dom, 'Data', (string) $run->document_date?->toDateString()));
        $document->appendChild($this->text($dom, 'Numero', (string) $run->document_number));
        $document->appendChild($this->text($dom, 'ImportoTotaleDocumento', SelfBillingMath::amount($run->total_gross)));

        $statement = __('self_billing.document.it_statement', [
            'agreement' => $agreement->agreement_number,
            'date' => $agreement->acceptance_signed_on?->format('d/m/Y') ?? $agreement->accepted_at?->format('d/m/Y') ?? $agreement->effective_from->format('d/m/Y'),
        ], 'it');

        foreach ($this->optional->chunkCausale($statement) as $chunk) {
            $document->appendChild($this->text($dom, 'Causale', $chunk));
        }

        $general->appendChild($document);

        $contract = $dom->createElement('DatiContratto');
        $contract->appendChild($this->text($dom, 'IdDocumento', $agreement->agreement_number));
        $signed = $agreement->acceptance_signed_on ?? $agreement->accepted_at;

        if ($signed !== null) {
            $contract->appendChild($this->text($dom, 'Data', $signed->toDateString()));
        }

        $general->appendChild($contract);

        if ($run->document_type === 'TD20' && $lines->isNotEmpty()) {
            $linked = $dom->createElement('DatiFattureCollegate');
            $linked->appendChild($this->text($dom, 'IdDocumento', (string) ($lines->first()?->source_reference ?: $agreement->agreement_number)));
            $linked->appendChild($this->text($dom, 'Data', (string) ($lines->first()?->performance_date?->toDateString() ?? $run->document_date?->toDateString())));
            $general->appendChild($linked);
        }

        foreach ($this->deliveryNotes($lines) as $reference => $info) {
            $ddt = $dom->createElement('DatiDDT');
            $ddt->appendChild($this->text($dom, 'NumeroDDT', mb_substr($reference, 0, 20)));
            $ddt->appendChild($this->text($dom, 'DataDDT', $info['date']));

            foreach ($info['lines'] as $number) {
                $ddt->appendChild($this->text($dom, 'RiferimentoNumeroLinea', (string) $number));
            }

            $general->appendChild($ddt);
        }

        return $general;
    }

    /**
     * The goods receipts the lines come from, as delivery notes: reference, date and the line numbers they cover.
     *
     * @param  Collection<int, SelfBillingRunLine>  $lines
     * @return array<string, array{date: string, lines: list<int>}>
     */
    private function deliveryNotes(Collection $lines): array
    {
        $notes = [];

        foreach ($lines as $line) {
            if ($line->source_kind !== 'RECEIPT_LINE' || $line->source_reference === null || $line->source_reference === '') {
                continue;
            }

            $notes[$line->source_reference] ??= ['date' => (string) $line->performance_date?->toDateString(), 'lines' => []];
            $notes[$line->source_reference]['lines'][] = $line->line_number;
        }

        return $notes;
    }

    /**
     * @param  Collection<int, SelfBillingRunLine>  $lines
     */
    private function goodsAndServices(DOMDocument $dom, SelfBillingRun $run, SelfBillingAgreement $agreement, Collection $lines): DOMElement
    {
        $goods = $dom->createElement('DatiBeniServizi');

        foreach ($lines as $line) {
            $rate = SelfBillingMath::rate($line->vat_rate);
            $nature = Decimal::isZero($rate) ? $this->nature($line->vat_nature, $line->line_number) : null;

            $detail = $dom->createElement('DettaglioLinee');
            $detail->appendChild($this->text($dom, 'NumeroLinea', (string) $line->line_number));
            $detail->appendChild($this->text($dom, 'Descrizione', mb_substr($line->description, 0, 1000)));
            $detail->appendChild($this->text($dom, 'Quantita', SelfBillingMath::plain($line->quantity, 4)));

            if ($line->uom !== null && trim($line->uom) !== '') {
                $detail->appendChild($this->text($dom, 'UnitaMisura', mb_substr($line->uom, 0, 10)));
            }

            $detail->appendChild($this->text($dom, 'PrezzoUnitario', SelfBillingMath::plain($line->unit_price, 4)));
            $detail->appendChild($this->text($dom, 'PrezzoTotale', SelfBillingMath::amount($line->net_amount)));
            $detail->appendChild($this->text($dom, 'AliquotaIVA', $rate));

            if ($nature !== null) {
                $detail->appendChild($this->text($dom, 'Natura', $nature));
            }

            $goods->appendChild($detail);
        }

        foreach ($run->vat_breakdown ?? [] as $row) {
            $summary = $dom->createElement('DatiRiepilogo');
            $summary->appendChild($this->text($dom, 'AliquotaIVA', SelfBillingMath::rate($row['rate'])));

            if ($row['nature'] !== null) {
                $summary->appendChild($this->text($dom, 'Natura', $row['nature']));
            }

            $summary->appendChild($this->text($dom, 'ImponibileImporto', SelfBillingMath::amount($row['taxable'])));
            $summary->appendChild($this->text($dom, 'Imposta', SelfBillingMath::amount($row['tax'])));

            if ($row['nature'] === null) {
                $summary->appendChild($this->text($dom, 'EsigibilitaIVA', 'I'));
            } else {
                $reference = $agreement->vat_legal_reference ?: ((string) (config('fiscal_it.legal_references')[$row['nature']] ?? ''));

                if ($reference !== '') {
                    $summary->appendChild($this->text($dom, 'RiferimentoNormativo', mb_substr($reference, 0, 100)));
                }
            }

            $goods->appendChild($summary);
        }

        return $goods;
    }

    private function payment(DOMDocument $dom, SelfBillingRun $run, SelfBillingParty $supplier): DOMElement
    {
        $payment = $dom->createElement('DatiPagamento');
        $payment->appendChild($this->text($dom, 'CondizioniPagamento', 'TP02'));
        $detail = $dom->createElement('DettaglioPagamento');
        $detail->appendChild($this->text($dom, 'ModalitaPagamento', (string) config('self_billing.it.payment_mode')));

        if ($run->payment_due_date !== null) {
            $detail->appendChild($this->text($dom, 'DataScadenzaPagamento', $run->payment_due_date->toDateString()));
        }

        $detail->appendChild($this->text($dom, 'ImportoPagamento', SelfBillingMath::amount($run->total_gross)));
        $iban = strtoupper((string) preg_replace('/\s+/', '', (string) $supplier->iban));

        if (preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban) === 1) {
            $detail->appendChild($this->text($dom, 'IBAN', $iban));
        }

        $payment->appendChild($detail);

        return $payment;
    }

    private function nature(?string $nature, int $lineNumber): string
    {
        if ($nature === null || preg_match('/^N[1-7](\.[1-9])?$/', $nature) !== 1) {
            throw new BusinessRuleException(__('self_billing.errors.vat_nature_missing', ['line' => $lineNumber]));
        }

        return $nature;
    }

    private function vatCode(?string $value, string $field): string
    {
        $code = (string) preg_replace('/^[A-Z]{2}(?=\d)/', '', strtoupper(trim((string) $value)));

        if ($code === '') {
            throw new BusinessRuleException(__('self_billing.errors.party_data_missing', ['party' => $field, 'field' => 'vat_number']));
        }

        return $code;
    }

    private function text(DOMDocument $dom, string $name, string $value): DOMElement
    {
        $element = $dom->createElement($name);
        $element->appendChild($dom->createTextNode($value));

        return $element;
    }
}
