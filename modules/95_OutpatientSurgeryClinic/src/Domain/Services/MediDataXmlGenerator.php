<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

use DOMDocument;
use DOMElement;
use Modules\OutpatientSurgeryClinic\Domain\Enums\TariffSystem;

/**
 * Builds the XML payload of a Swiss medical invoice for the exchange through MediData (structure of the forum datenaustausch invoice request): the
 * provider with ZSR and GLN, the patient, the insurers of the claim split (tiers payant for the covered quota, tiers garant for the patient balance, the
 * supplementary LCA insurance as a second payer), and the tariff records: TARMED (tariff type 001) and TARDOC (007) services in tax points for the
 * ambulatory episodes, SwissDRG (cost weight times base rate) for the stationary ones. The payload is generated for the exchange with the billing
 * partner; it is not a certified schema validation.
 */
final class MediDataXmlGenerator
{
    private const string NAMESPACE_URI = 'http://www.forum-datenaustausch.ch/invoice';

    /**
     * @param  array{invoice_number: string, date: string, currency: string, language: string, care_setting: string, tariff_system: string, provider: array{name: string, zsr: string|null, gln: string|null, canton: string|null}, patient: array{name: string, birth_date: string|null, insurance_number: string|null}, treatment: array{begin: string, end: string, reason: string}, services: list<array{code: string, description: string, quantity: int, points: float, point_value: float, amount: float}>, drg: array{code: string, cost_weight: float, base_rate: float}|null, payers: list<array{sequence: int, payer_type: string, payer_name: string, covered: float, patient: float}>, total: float, patient_amount: float}  $invoice
     */
    public function generate(array $invoice): string
    {
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;

        $root = $document->createElementNS(self::NAMESPACE_URI, 'request');
        $root->setAttribute('language', $invoice['language']);
        $root->setAttribute('modus', 'production');
        $document->appendChild($root);

        $payload = $this->child($document, $root, 'payload', ['type' => 'invoice', 'storno' => '0', 'copy' => '0']);
        $body = $this->child($document, $payload, 'body', ['role' => 'physician', 'place' => $invoice['care_setting'] === 'stationary' ? 'hospital' : 'practice']);

        $prolog = $this->child($document, $body, 'prolog');
        $this->child($document, $prolog, 'generator', ['name' => 'FatturaFacile', 'version' => '1.0']);

        $this->child($document, $body, 'tiers_payant', ['payment_period' => 'P30D']);
        $balance = $this->child($document, $body, 'balance', [
            'currency' => $invoice['currency'],
            'amount' => $this->money($invoice['total']),
            'amount_due' => $this->money($invoice['patient_amount']),
        ]);
        $this->child($document, $balance, 'vat', ['vat' => '0.00']);

        $payers = $this->child($document, $body, 'payers');

        foreach ($invoice['payers'] as $payer) {
            $this->child($document, $payers, 'payer', [
                'sequence' => (string) $payer['sequence'],
                'type' => $payer['payer_type'],
                'name' => $payer['payer_name'],
                'covered' => $this->money($payer['covered']),
                'patient_share' => $this->money($payer['patient']),
            ]);
        }

        $provider = $this->child($document, $body, 'biller', ['zsr' => (string) $invoice['provider']['zsr'], 'ean_party' => (string) $invoice['provider']['gln']]);
        $this->child($document, $provider, 'company')->appendChild($document->createTextNode($invoice['provider']['name']));

        $patientAttributes = ['birthdate' => (string) $invoice['patient']['birth_date']];

        if ($invoice['patient']['insurance_number'] !== null) {
            $patientAttributes['ssn'] = $invoice['patient']['insurance_number'];
        }

        $patient = $this->child($document, $body, 'patient', $patientAttributes);
        $this->child($document, $patient, 'person')->appendChild($document->createTextNode($invoice['patient']['name']));

        $this->child($document, $body, 'treatment', [
            'date_begin' => $invoice['treatment']['begin'],
            'date_end' => $invoice['treatment']['end'],
            'canton' => (string) $invoice['provider']['canton'],
            'reason' => $invoice['treatment']['reason'],
            'invoice_number' => $invoice['invoice_number'],
        ]);

        $this->services($document, $body, $invoice);

        return (string) $document->saveXML();
    }

    /**
     * @param  array<string, mixed>  $invoice
     */
    private function services(DOMDocument $document, DOMElement $body, array $invoice): void
    {
        $system = TariffSystem::from((string) $invoice['tariff_system']);

        if ($system === TariffSystem::SWISSDRG && $invoice['drg'] !== null) {
            $drg = $this->child($document, $body, 'drg', [
                'code' => $invoice['drg']['code'],
                'cost_weight' => number_format($invoice['drg']['cost_weight'], 3, '.', ''),
                'base_rate' => $this->money($invoice['drg']['base_rate']),
                'amount' => $this->money($invoice['drg']['cost_weight'] * $invoice['drg']['base_rate']),
            ]);
            $drg->setAttribute('currency', (string) $invoice['currency']);

            return;
        }

        $services = $this->child($document, $body, 'services');
        $tariffElement = $system === TariffSystem::TARDOC ? 'record_tardoc' : 'record_tarmed';
        $tariffType = $system === TariffSystem::TARDOC ? '007' : '001';

        foreach ($invoice['services'] as $index => $service) {
            $this->child($document, $services, $tariffElement, [
                'record_id' => (string) ($index + 1),
                'tariff_type' => $tariffType,
                'code' => $service['code'],
                'name' => $service['description'],
                'quantity' => (string) $service['quantity'],
                'unit_mt' => number_format($service['points'], 2, '.', ''),
                'unit_factor_mt' => number_format($service['point_value'], 4, '.', ''),
                'amount' => $this->money($service['amount']),
                'date_begin' => $invoice['treatment']['begin'],
                'vat_rate' => '0',
            ]);
        }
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
