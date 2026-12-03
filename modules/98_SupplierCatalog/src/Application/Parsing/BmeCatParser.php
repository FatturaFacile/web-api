<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use DOMElement;
use DOMNode;
use Generator;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;
use XMLReader;

/**
 * BMEcat 1.2 and BMEcat 2005 catalogues (also the ELDAS profile, see EldasParser) read with a pull parser: only the current ARTICLE (1.2)
 * or PRODUCT (2005) element is expanded into a small DOM node, so a catalogue of any size runs in constant memory.
 *
 * Transactions: T_NEW_CATALOG and T_UPDATE_PRODUCTS yield full articles (mode="delete" marks the article discontinued), T_UPDATE_PRICES yields
 * partial price records that only change an article that exists. ETIM classification (ARTICLE_FEATURES with an ETIM reference system) fills the
 * class, the version and the key/value features; MIME_INFO fills images and data sheets; the *_TO_CATALOGGROUP_MAP of the catalogue gives the
 * merchandise group; user defined extensions (UDX.*) named like discount group, price unit or lead time are honoured for the ELDAS profile.
 */
class BmeCatParser implements CatalogParser
{
    public function parse(string $path, ParseContext $context): Generator
    {
        $previous = libxml_use_internal_errors(true);
        $reader = new XMLReader;

        if (! $reader->open($path, null, LIBXML_NONET | LIBXML_COMPACT | LIBXML_PARSEHUGE)) {
            libxml_use_internal_errors($previous);

            throw SupplierCatalogException::because('file_unreadable');
        }

        $transaction = 'T_NEW_CATALOG';
        $count = 0;

        try {
            while ($reader->read()) {
                if ($reader->nodeType !== XMLReader::ELEMENT) {
                    continue;
                }

                $name = $reader->localName;

                if (in_array($name, ['T_NEW_CATALOG', 'T_UPDATE_PRODUCTS', 'T_UPDATE_PRICES'], true)) {
                    $transaction = $name;

                    continue;
                }

                if ($name === 'CURRENCY' && $count === 0) {
                    $currency = strtoupper(trim($reader->readString()));

                    if (strlen($currency) === 3) {
                        $context->currency = $currency;
                    }

                    continue;
                }

                if (in_array($name, ['ARTICLE_TO_CATALOGGROUP_MAP', 'PRODUCT_TO_CATALOGGROUP_MAP'], true)) {
                    $node = $reader->expand();
                    $record = $node instanceof DOMElement ? $this->groupMap($node) : null;
                    $reader->next();

                    if ($record !== null) {
                        yield $record;
                    }

                    continue;
                }

                if (! in_array($name, ['ARTICLE', 'PRODUCT'], true)) {
                    continue;
                }

                $node = $reader->expand();
                $count++;

                if ($node instanceof DOMElement) {
                    $record = $this->article($node, $transaction, $context, $count);

                    if ($record !== null) {
                        yield $record;
                    }
                }

                $reader->next();
            }

            foreach (libxml_get_errors() as $error) {
                if ($error->level >= LIBXML_ERR_ERROR) {
                    throw SupplierCatalogException::because('invalid_xml', ['detail' => trim($error->message), 'line' => $error->line]);
                }
            }
        } finally {
            $reader->close();
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }

    private function article(DOMElement $article, string $transaction, ParseContext $context, int $position): ?CatalogRecord
    {
        $sku = $this->text($this->find($article, ['SUPPLIER_AID'])) ?? $this->text($this->find($article, ['SUPPLIER_PID'])) ?? $this->text($this->find($article, ['ARTICLE_ID']));

        if ($sku === null) {
            $context->error($position, 'missing_supplier_aid');

            return null;
        }

        $sku = substr($sku, 0, 80);

        if (strtolower($article->getAttribute('mode')) === 'delete') {
            return new CatalogRecord($sku, ['availability_status' => 'discontinued'], true, $position);
        }

        $fields = ['currency' => $context->currency];
        $details = $this->child($article, 'ARTICLE_DETAILS') ?? $this->child($article, 'PRODUCT_DETAILS');
        $order = $this->child($article, 'ARTICLE_ORDER_DETAILS') ?? $this->child($article, 'PRODUCT_ORDER_DETAILS');
        $prices = $this->child($article, 'ARTICLE_PRICE_DETAILS') ?? $this->child($article, 'PRODUCT_PRICE_DETAILS');

        if ($details !== null) {
            $fields += array_filter([
                'short_description' => TextNormalizer::text($this->text($this->child($details, 'DESCRIPTION_SHORT')), 500),
                'long_description' => TextNormalizer::text($this->text($this->child($details, 'DESCRIPTION_LONG'))),
                'ean_gtin' => $this->ean($details),
                'manufacturer_code' => TextNormalizer::text($this->text($this->child($details, 'MANUFACTURER_AID')) ?? $this->text($this->child($details, 'MANUFACTURER_PID')), 80),
                'manufacturer_name' => TextNormalizer::text($this->text($this->child($details, 'MANUFACTURER_NAME')), 120),
                'lead_time_days' => $this->days($this->text($this->child($details, 'DELIVERY_TIME'))),
                'availability_status' => $this->status($details),
            ], static fn (mixed $value): bool => $value !== null);
        }

        if ($order !== null) {
            $unit = $this->text($this->child($order, 'ORDER_UNIT')) ?? $this->text($this->child($order, 'CONTENT_UNIT'));
            $fields += array_filter([
                'unit_of_measure' => TextNormalizer::unit($unit),
                'moq' => TextNormalizer::decimal($this->text($this->child($order, 'QUANTITY_MIN'))),
                'order_multiple' => TextNormalizer::decimal($this->text($this->child($order, 'QUANTITY_INTERVAL'))),
                'price_unit_multiplier' => $this->child($order, 'PRICE_QUANTITY') !== null ? TextNormalizer::priceUnit(TextNormalizer::decimal($this->text($this->child($order, 'PRICE_QUANTITY')))) : null,
            ], static fn (mixed $value): bool => $value !== null);
        }

        $fields = $this->price($prices, $fields);
        $fields = $this->extensions($article, $fields);

        if ($transaction !== 'T_UPDATE_PRICES') {
            $fields = $this->features($article, $fields);
            $fields = $this->media($article, $fields);
        }

        $partial = $transaction === 'T_UPDATE_PRICES';

        if (! isset($fields['list_price']) && ! $partial && $transaction === 'T_NEW_CATALOG') {
            $context->error($position, 'missing_price');

            return null;
        }

        return new CatalogRecord($sku, $fields, $partial, $position);
    }

    /**
     * Price of the article: the customer net price when the catalogue has one, else the list price, else the first price. A PRICE_FACTOR
     * multiplies the amount; the lowest LOWER_BOUND of the first price sets the minimum order quantity when the order details give none.
     *
     * @param  array<string, mixed>  $fields
     * @return array<string, mixed>
     */
    private function price(?DOMElement $details, array $fields): array
    {
        if ($details === null) {
            return $fields;
        }

        $candidates = [];

        foreach ($details->childNodes as $node) {
            if ($node instanceof DOMElement && in_array($node->localName, ['ARTICLE_PRICE', 'PRODUCT_PRICE'], true)) {
                $candidates[] = $node;
            }
        }

        $chosen = null;

        foreach (['net_customer', 'net_list', 'gros_list'] as $type) {
            foreach ($candidates as $candidate) {
                if (strtolower($candidate->getAttribute('price_type')) === $type && $chosen === null) {
                    $chosen = $candidate;
                }
            }
        }

        $chosen ??= $candidates[0] ?? null;

        if ($chosen === null) {
            return $fields;
        }

        $amount = TextNormalizer::decimal($this->text($this->child($chosen, 'PRICE_AMOUNT')));

        if ($amount !== null) {
            $fields['list_price'] = round($amount * (TextNormalizer::decimal($this->text($this->child($chosen, 'PRICE_FACTOR'))) ?? 1.0), 4);
            $fields['is_net_price'] = strtolower($chosen->getAttribute('price_type')) === 'net_customer';
        }

        $currency = strtoupper((string) $this->text($this->child($chosen, 'PRICE_CURRENCY')));

        if (strlen($currency) === 3) {
            $fields['currency'] = $currency;
        }

        $tax = TextNormalizer::decimal($this->text($this->child($chosen, 'TAX')) ?? $this->text($this->find($chosen, ['TAX_DETAILS', 'TAX'])));

        if ($tax !== null) {
            $fields['vat_rate'] = round($tax <= 1.0 ? $tax * 100 : $tax, 2);
        }

        $bound = TextNormalizer::decimal($this->text($this->child($chosen, 'LOWER_BOUND')));

        if ($bound !== null && $bound > 1 && ! isset($fields['moq'])) {
            $fields['moq'] = $bound;
        }

        return $fields;
    }

    /**
     * ETIM classification and features. The reference system "ETIM-7.0" gives the version, REFERENCE_FEATURE_GROUP_ID the class (EC######),
     * every FEATURE an entry feature code => {value, unit}; features of other systems are kept in the raw attributes.
     *
     * @param  array<string, mixed>  $fields
     * @return array<string, mixed>
     */
    private function features(DOMElement $article, array $fields): array
    {
        $etim = [];
        $other = [];

        foreach ($article->childNodes as $node) {
            if (! $node instanceof DOMElement || ! in_array($node->localName, ['ARTICLE_FEATURES', 'PRODUCT_FEATURES'], true)) {
                continue;
            }

            $system = (string) $this->text($this->child($node, 'REFERENCE_FEATURE_SYSTEM_NAME'));
            $isEtim = stripos($system, 'ETIM') !== false;

            if ($isEtim) {
                if (preg_match('/(\d+(?:\.\d+)*)/', $system, $version) === 1) {
                    $fields['etim_version'] = substr($version[1], 0, 16);
                }

                $class = TextNormalizer::text($this->text($this->child($node, 'REFERENCE_FEATURE_GROUP_ID')), 16);

                if ($class !== null) {
                    $fields['etim_class_code'] = $class;
                }
            }

            foreach ($node->childNodes as $feature) {
                if (! $feature instanceof DOMElement || $feature->localName !== 'FEATURE') {
                    continue;
                }

                $key = TextNormalizer::text($this->text($this->child($feature, 'FNAME')), 120);

                if ($key === null) {
                    continue;
                }

                $values = [];

                foreach ($feature->childNodes as $part) {
                    if ($part instanceof DOMElement && $part->localName === 'FVALUE') {
                        $values[] = trim($part->textContent);
                    }
                }

                $entry = ['value' => count($values) === 1 ? $values[0] : $values, 'unit' => TextNormalizer::text($this->text($this->child($feature, 'FUNIT')), 20)];

                if ($isEtim) {
                    $etim[$key] = array_filter($entry, static fn (mixed $value): bool => $value !== null);
                } else {
                    $other[$key] = $entry['value'];
                }
            }
        }

        if ($etim !== []) {
            $fields['etim_features'] = $etim;
        }

        if ($other !== []) {
            $fields['raw_attributes'] = ($fields['raw_attributes'] ?? []) + ['features' => $other];
        }

        return $fields;
    }

    /**
     * @param  array<string, mixed>  $fields
     * @return array<string, mixed>
     */
    private function media(DOMElement $article, array $fields): array
    {
        $images = [];
        $sheets = [];

        foreach ($this->descendants($article, 'MIME') as $mime) {
            $source = TextNormalizer::text($this->text($this->child($mime, 'MIME_SOURCE')));

            if ($source === null) {
                continue;
            }

            $type = strtolower((string) $this->text($this->child($mime, 'MIME_TYPE')));
            $purpose = strtolower((string) $this->text($this->child($mime, 'MIME_PURPOSE')));

            if (str_starts_with($type, 'image') || in_array($purpose, ['normal', 'detail', 'thumbnail'], true) && ! str_contains($type, 'pdf')) {
                $images[] = $source;
            } elseif (str_contains($type, 'pdf') || in_array($purpose, ['data_sheet', 'safety_data_sheet', 'manual'], true) || str_ends_with(strtolower($source), '.pdf')) {
                $sheets[] = $source;
            }
        }

        if ($images !== []) {
            $fields['image_urls'] = array_values(array_unique($images));
        }

        if ($sheets !== []) {
            $fields['datasheet_urls'] = array_values(array_unique($sheets));
        }

        return $fields;
    }

    /**
     * User defined extensions: discount group, price unit and lead time of the Swiss ELDAS profile.
     *
     * @param  array<string, mixed>  $fields
     * @return array<string, mixed>
     */
    private function extensions(DOMElement $article, array $fields): array
    {
        foreach ($this->descendants($article, null) as $element) {
            $name = strtoupper((string) $element->localName);
            $value = TextNormalizer::text($element->textContent);

            if ($value === null || ! str_starts_with($name, 'UDX') && ! in_array($name, ['DISCOUNT_GROUP', 'RABATTGRUPPE'], true)) {
                continue;
            }

            if (str_contains($name, 'RABATT') || str_contains($name, 'DISCOUNT')) {
                $fields['discount_family_code'] = substr($value, 0, 40);
            } elseif (str_contains($name, 'PREISEINHEIT') || str_contains($name, 'PRICE_UNIT')) {
                $fields['price_unit_multiplier'] = TextNormalizer::priceUnit(TextNormalizer::decimal($value));
            } elseif (str_contains($name, 'LIEFERFRIST') || str_contains($name, 'LEAD')) {
                $fields['lead_time_days'] = $this->days($value);
            } elseif (str_contains($name, 'WARENGRUPPE') || str_contains($name, 'MERCHANDISE')) {
                $fields['merchandise_group_code'] = substr($value, 0, 40);
            }
        }

        return $fields;
    }

    private function groupMap(DOMElement $map): ?CatalogRecord
    {
        $sku = $this->text($this->child($map, 'ART_ID')) ?? $this->text($this->child($map, 'PRODUCT_ID'));
        $group = $this->text($this->child($map, 'CATALOG_GROUP_ID'));

        return $sku === null || $group === null ? null : new CatalogRecord(substr($sku, 0, 80), ['merchandise_group_code' => substr($group, 0, 40)], true);
    }

    private function ean(DOMElement $details): ?string
    {
        $direct = $this->text($this->child($details, 'EAN'));

        if ($direct !== null) {
            return $direct;
        }

        foreach ($this->descendants($details, 'INTERNATIONAL_PID') as $pid) {
            if (in_array(strtolower($pid->getAttribute('type')), ['ean', 'gtin'], true)) {
                return TextNormalizer::text($pid->textContent);
            }
        }

        return null;
    }

    private function status(DOMElement $details): ?string
    {
        foreach ($this->descendants($details, 'ARTICLE_STATUS') as $status) {
            return strtolower($status->getAttribute('type')) === 'new' ? 'new' : null;
        }

        return null;
    }

    private function days(?string $value): ?int
    {
        $number = TextNormalizer::decimal($value);

        return $number === null || $number < 0 ? null : (int) min(65535, ceil($number));
    }

    private function child(DOMNode $parent, string $name): ?DOMElement
    {
        foreach ($parent->childNodes as $node) {
            if ($node instanceof DOMElement && $node->localName === $name) {
                return $node;
            }
        }

        return null;
    }

    /**
     * @param  list<string>  $path
     */
    private function find(DOMNode $from, array $path): ?DOMElement
    {
        $current = $from;

        foreach ($path as $name) {
            $current = $this->child($current, $name);

            if ($current === null) {
                return null;
            }
        }

        return $current instanceof DOMElement ? $current : null;
    }

    /**
     * @return list<DOMElement>
     */
    private function descendants(DOMElement $from, ?string $name): array
    {
        $found = [];
        $stack = [$from];

        while ($stack !== []) {
            $node = array_pop($stack);

            foreach ($node->childNodes as $child) {
                if (! $child instanceof DOMElement) {
                    continue;
                }

                if ($name === null || $child->localName === $name) {
                    $found[] = $child;
                }

                $stack[] = $child;
            }
        }

        return $found;
    }

    private function text(?DOMNode $node): ?string
    {
        if ($node === null) {
            return null;
        }

        $value = trim($node->textContent);

        return $value === '' ? null : $value;
    }
}
