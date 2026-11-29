<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Services;

use XMLWriter;

/**
 * Well-formed XML payload of the electronic fulfilment: Adempimento Unico (MUI) for an Italian deed, Grundbuch / ZEFIX notification for a Swiss one.
 * Amounts are written with two decimals; every text is escaped by the writer. The payload is stored with the submission and exported as it is.
 */
final class MuiXmlGenerator
{
    public function __construct(private readonly string $namespace) {}

    /**
     * @param  array<string, mixed>  $data  dossier, deed, repertory, parties, assets and taxes (cents) of the submission
     */
    public function generate(array $data): string
    {
        $swiss = ($data['jurisdiction'] ?? 'IT') === 'CH';
        $writer = new XMLWriter;
        $writer->openMemory();
        $writer->setIndent(true);
        $writer->setIndentString('  ');
        $writer->startDocument('1.0', 'UTF-8');
        $writer->startElementNs(null, $swiss ? 'GrundbuchNotification' : 'AdempimentoUnico', $this->namespace);
        $writer->writeAttribute('version', '1.0');

        $writer->startElement('Header');
        $this->text($writer, 'DossierCode', (string) $data['dossier_code']);
        $this->text($writer, 'Jurisdiction', (string) $data['jurisdiction']);
        $this->text($writer, 'Canton', (string) ($data['canton'] ?? ''));
        $this->text($writer, 'GeneratedAt', (string) $data['generated_at']);
        $writer->endElement();

        $writer->startElement('Deed');
        $this->text($writer, 'Category', (string) $data['category']);
        $this->text($writer, 'StipulationDate', (string) ($data['stipulation_date'] ?? ''));
        $writer->startElement('Notary');
        $writer->writeAttribute('registry', (string) ($data['notary_registry'] ?? ''));
        $writer->text((string) ($data['notary_name'] ?? ''));
        $writer->endElement();
        $writer->startElement('Repertory');
        $writer->writeAttribute('series', (string) ($data['repertory']['series'] ?? ''));
        $writer->writeAttribute('year', (string) ($data['repertory']['year'] ?? ''));
        $writer->writeAttribute('number', (string) ($data['repertory']['number'] ?? ''));
        $writer->writeAttribute('collection', (string) ($data['repertory']['collection'] ?? ''));
        $writer->endElement();
        $this->text($writer, 'DeclaredValue', $this->amount((int) ($data['declared_value_cents'] ?? 0)));
        $writer->endElement();

        $writer->startElement('Parties');

        foreach ($data['parties'] as $party) {
            $writer->startElement('Party');
            $writer->writeAttribute('role', (string) $party['role']);
            $writer->writeAttribute('fiscalCode', (string) ($party['fiscal_code'] ?? ''));
            $writer->text((string) $party['name']);
            $writer->endElement();
        }

        $writer->endElement();

        $writer->startElement('Assets');

        foreach ($data['assets'] as $asset) {
            $writer->startElement('Asset');
            $writer->writeAttribute('type', (string) $asset['asset_type']);

            foreach (['foglio', 'particella', 'subalterno', 'cadastral_category', 'egrid', 'grundbuch_folio', 'zefix_uid', 'description'] as $field) {
                if (($asset[$field] ?? null) !== null && $asset[$field] !== '') {
                    $this->text($writer, $this->pascal($field), (string) $asset[$field]);
                }
            }

            $this->text($writer, 'DeclaredPrice', $this->amount((int) ($asset['declared_price_cents'] ?? 0)));
            $this->text($writer, 'CadastralValue', $this->amount((int) ($asset['cadastral_value_cents'] ?? 0)));
            $writer->endElement();
        }

        $writer->endElement();

        $writer->startElement('Taxes');
        $writer->writeAttribute('currency', $swiss ? 'CHF' : 'EUR');

        foreach ($data['taxes'] as $code => $cents) {
            $this->text($writer, $this->pascal((string) $code), $this->amount((int) $cents));
        }

        $writer->endElement();
        $writer->endElement();
        $writer->endDocument();

        return $writer->outputMemory();
    }

    private function text(XMLWriter $writer, string $name, string $value): void
    {
        $writer->startElement($name);
        $writer->text($value);
        $writer->endElement();
    }

    private function amount(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }

    private function pascal(string $snake): string
    {
        return str_replace(' ', '', ucwords(str_replace('_', ' ', $snake)));
    }
}
