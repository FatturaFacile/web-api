<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Services;

use DOMDocument;
use DOMElement;

/**
 * Builds the XML payload of a Swiss medical invoice (tariff 590, tiers garant) in the structure of the forum datenaustausch invoice request: provider with
 * ZSR and GLN, patient, one record per service with tariff type, code, quantity, tax points and amount. The payload is generated for the exchange with
 * the billing partner; it is not a certified schema validation.
 */
final class SwissMedicalInvoiceXml
{
    /**
     * @param  array{invoice_number: string, date: string, currency: string, namespace: string, provider: array{name: string, zsr: string|null, gln: string|null, canton: string|null}, patient: array{name: string, birth_date: string, sex: string}, services: list<array{code: string, description: string, quantity: int, tax_points: int, tax_point_value: float, amount: float}>, total: float}  $invoice
     */
    public function generate(array $invoice): string
    {
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;

        $root = $document->createElementNS($invoice['namespace'], 'request');
        $root->setAttribute('language', 'it');
        $root->setAttribute('modus', 'production');
        $document->appendChild($root);

        $payload = $this->child($document, $root, 'payload', ['type' => 'invoice', 'storno' => '0', 'copy' => '0']);
        $body = $this->child($document, $payload, 'body', ['role' => 'physician', 'place' => 'practice']);

        $prolog = $this->child($document, $body, 'prolog');
        $this->child($document, $prolog, 'generator', ['name' => 'FatturaFacile', 'version' => '1.0']);

        $this->child($document, $body, 'tiers_garant', ['payment_period' => 'P30D']);
        $balance = $this->child($document, $body, 'balance', ['currency' => $invoice['currency'], 'amount' => $this->money($invoice['total']), 'amount_due' => $this->money($invoice['total'])]);
        $this->child($document, $balance, 'vat', ['vat' => '0.00']);

        $provider = $this->child($document, $body, 'biller', ['zsr' => (string) $invoice['provider']['zsr'], 'ean_party' => (string) $invoice['provider']['gln']]);
        $this->child($document, $provider, 'company')->appendChild($document->createTextNode($invoice['provider']['name']));

        $patient = $this->child($document, $body, 'patient', ['gender' => $invoice['patient']['sex'], 'birthdate' => $invoice['patient']['birth_date']]);
        $this->child($document, $patient, 'person')->appendChild($document->createTextNode($invoice['patient']['name']));

        $treatment = $this->child($document, $body, 'treatment', ['date_begin' => $invoice['date'], 'date_end' => $invoice['date'], 'canton' => (string) $invoice['provider']['canton'], 'reason' => 'disease']);
        $services = $this->child($document, $body, 'services');

        foreach ($invoice['services'] as $index => $service) {
            $this->child($document, $services, 'record_tariff', [
                'record_id' => (string) ($index + 1),
                'tariff_type' => '590',
                'code' => $service['code'],
                'name' => $service['description'],
                'quantity' => (string) $service['quantity'],
                'unit_mt' => number_format($service['tax_points'] / max(1, $service['quantity']), 2, '.', ''),
                'unit_factor_mt' => number_format($service['tax_point_value'], 4, '.', ''),
                'amount' => $this->money($service['amount']),
                'date_begin' => $invoice['date'],
                'vat_rate' => '0',
            ]);
        }

        $treatment->setAttribute('invoice_number', $invoice['invoice_number']);

        return (string) $document->saveXML();
    }

    /**
     * @param  array<string, string>  $attributes
     */
    private function child(DOMDocument $document, DOMElement $parent, string $name, array $attributes = []): DOMElement
    {
        $element = $document->createElementNS($parent->namespaceURI, $name);

        foreach ($attributes as $key => $value) {
            $element->setAttribute($key, $value);
        }

        $parent->appendChild($element);

        return $element;
    }

    private function money(float $amount): string
    {
        return number_format($amount, 2, '.', '');
    }
}
