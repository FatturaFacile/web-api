<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Parsers;

use DOMDocument;
use DOMNode;
use DOMXPath;
use JsonException;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;

/**
 * Safe access to the payload of a receipt or a reporting flow, as XML (namespace agnostic: the elements are found by their local name) or as JSON.
 * DOCTYPE declarations are refused, so no entity can be expanded and no external resource can be fetched.
 */
final class PayloadReader
{
    private ?DOMXPath $xpath = null;

    /**
     * @param  array<string, mixed>  $json
     */
    private function __construct(private readonly ?DOMDocument $document, private readonly array $json) {}

    /**
     * @throws HubException payload_invalid
     */
    public static function from(string $payload, string $format): self
    {
        $payload = trim($payload);

        if ($payload === '') {
            throw HubException::because('payload_invalid');
        }

        if ($format === 'json') {
            try {
                $decoded = json_decode($payload, true, 32, JSON_THROW_ON_ERROR);
            } catch (JsonException) {
                throw HubException::because('payload_invalid');
            }

            if (! is_array($decoded)) {
                throw HubException::because('payload_invalid');
            }

            return new self(null, $decoded);
        }

        if (stripos($payload, '<!DOCTYPE') !== false || stripos($payload, '<!ENTITY') !== false) {
            throw HubException::because('payload_invalid');
        }

        $document = new DOMDocument;
        $previous = libxml_use_internal_errors(true);
        $loaded = $document->loadXML($payload, LIBXML_NONET | LIBXML_NOBLANKS);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if ($loaded === false) {
            throw HubException::because('payload_invalid');
        }

        return new self($document, []);
    }

    public function isXml(): bool
    {
        return $this->document !== null;
    }

    /**
     * First value among the candidate names (XML local names or JSON keys), trimmed; null when none is present or all are empty.
     *
     * @param  list<string>  $names
     */
    public function text(array $names, ?DOMNode $context = null): ?string
    {
        if ($this->document === null) {
            foreach ($names as $name) {
                $value = $this->json[$name] ?? null;

                if (is_scalar($value) && trim((string) $value) !== '') {
                    return trim((string) $value);
                }
            }

            return null;
        }

        foreach ($names as $name) {
            $nodes = $this->xpath()->query(($context === null ? '//' : './/')."*[local-name()='{$name}']", $context);

            if ($nodes !== false && $nodes->length > 0) {
                $value = trim($nodes->item(0)->textContent);

                if ($value !== '') {
                    return $value;
                }
            }
        }

        return null;
    }

    /**
     * The repeated element (XML) or the list under the key (JSON) that carries one entry per payment.
     *
     * @return list<array{node: DOMNode|null, data: array<string, mixed>}>
     */
    public function entries(string $name, string $jsonKey): array
    {
        if ($this->document === null) {
            $list = $this->json[$jsonKey] ?? [];

            return is_array($list) ? array_values(array_map(static fn (mixed $row): array => ['node' => null, 'data' => is_array($row) ? $row : []], $list)) : [];
        }

        $nodes = $this->xpath()->query("//*[local-name()='{$name}']");
        $entries = [];

        if ($nodes !== false) {
            foreach ($nodes as $node) {
                $entries[] = ['node' => $node, 'data' => []];
            }
        }

        return $entries;
    }

    /**
     * Value of a field of one entry: from the node (XML) or from the row (JSON).
     *
     * @param  array{node: DOMNode|null, data: array<string, mixed>}  $entry
     * @param  list<string>  $names
     */
    public function entryText(array $entry, array $names): ?string
    {
        if ($entry['node'] !== null) {
            return $this->text($names, $entry['node']);
        }

        foreach ($names as $name) {
            $value = $entry['data'][$name] ?? null;

            if (is_scalar($value) && trim((string) $value) !== '') {
                return trim((string) $value);
            }
        }

        return null;
    }

    /**
     * An amount in euros ("12.50") or already in cents (key ending with _cents) as integer cents.
     */
    public static function cents(?string $value, bool $alreadyCents = false): int
    {
        if ($value === null || $value === '') {
            return 0;
        }

        return $alreadyCents ? (int) $value : (int) round(((float) str_replace(',', '.', $value)) * 100);
    }

    private function xpath(): DOMXPath
    {
        return $this->xpath ??= new DOMXPath($this->document ?? new DOMDocument);
    }
}
