<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Services;

use DateTimeImmutable;
use DOMDocument;
use DOMNode;
use DOMXPath;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\ParsedDaticert;
use Throwable;

/**
 * Reads the daticert.xml of a PEC envelope or receipt (regole tecniche PEC, DM 2 November 2005, annex): the type, the error flag, the certified sender and
 * recipients, the subject, the issuing provider, the legal date and the identifier of the message. External entities are never loaded.
 */
final class DaticertParser
{
    private const string DATI = '/*[local-name()="postacert"]/*[local-name()="dati"]';

    private const string HEAD = '/*[local-name()="postacert"]/*[local-name()="intestazione"]';

    public function parse(string $xml): ?ParsedDaticert
    {
        if (trim($xml) === '') {
            return null;
        }

        $document = new DOMDocument;

        if (! @$document->loadXML($xml, LIBXML_NONET | LIBXML_NOCDATA)) {
            return null;
        }

        $root = $document->documentElement;

        if ($root === null || $root->localName !== 'postacert') {
            return null;
        }

        $xpath = new DOMXPath($document);
        $text = function (string $query) use ($xpath): ?string {
            $node = $this->node($xpath, $query);
            $value = $node === null ? '' : trim($node->textContent);

            return $value === '' ? null : $value;
        };

        $recipients = [];
        $recipientNodes = $xpath->query(self::HEAD.'/*[local-name()="destinatari"]');

        foreach ($recipientNodes === false ? [] : $recipientNodes as $node) {
            $address = trim($node->textContent);

            if ($address !== '') {
                $recipients[] = $address;
            }
        }

        $dati = self::DATI;

        return new ParsedDaticert(
            $root->getAttribute('tipo'),
            $root->getAttribute('errore') !== '' ? $root->getAttribute('errore') : 'nessuno',
            $text($dati.'/*[local-name()="identificativo"]'),
            $text($dati.'/*[local-name()="msgid"]'),
            $text($dati.'/*[local-name()="gestore-emittente"]'),
            $this->legalDate(
                $text($dati.'/*[local-name()="data"]/*[local-name()="giorno"]'),
                $text($dati.'/*[local-name()="data"]/*[local-name()="ora"]'),
                $this->attribute($this->node($xpath, $dati.'/*[local-name()="data"]'), 'zona'),
            ),
            $text(self::HEAD.'/*[local-name()="oggetto"]'),
            $text(self::HEAD.'/*[local-name()="mittente"]'),
            $recipients,
            $this->attribute($this->node($xpath, $dati.'/*[local-name()="ricevuta"]'), 'tipo'),
            $text($dati.'/*[local-name()="consegna"]'),
        );
    }

    private function node(DOMXPath $xpath, string $query): ?DOMNode
    {
        $nodes = $xpath->query($query);

        return $nodes === false ? null : $nodes->item(0);
    }

    private function attribute(?DOMNode $node, string $name): ?string
    {
        $attribute = $node?->attributes?->getNamedItem($name);

        return $attribute === null ? null : $attribute->nodeValue;
    }

    /**
     * "dd/mm/yyyy" + "HH:MM:SS" + zone "+0100" of the daticert, as an instant.
     */
    private function legalDate(?string $day, ?string $time, ?string $zone): ?DateTimeImmutable
    {
        if ($day === null) {
            return null;
        }

        try {
            $date = DateTimeImmutable::createFromFormat('d/m/Y H:i:s P', $day.' '.($time ?? '00:00:00').' '.$this->zone($zone));

            return $date === false ? null : $date;
        } catch (Throwable) {
            return null;
        }
    }

    private function zone(?string $zone): string
    {
        if ($zone !== null && preg_match('/^([+-])(\d{2}):?(\d{2})$/', trim($zone), $match) === 1) {
            return $match[1].$match[2].':'.$match[3];
        }

        return '+00:00';
    }
}
