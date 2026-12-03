<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use DOMDocument;
use DOMElement;
use DOMXPath;

/**
 * Sanitises the HTML and CSS a tenant writes in a template before it reaches the PDF engine. The PDF renderer fetches nothing from the network, so the
 * markup may not load remote content (image sources are limited to data: images), run script, embed frames or submit forms.
 */
final class HtmlSanitizer
{
    private const array REMOVED_TAGS = ['script', 'iframe', 'object', 'embed', 'link', 'meta', 'base', 'form', 'input', 'button', 'textarea', 'select', 'style', 'frame', 'frameset', 'applet', 'audio', 'video', 'svg', 'math'];

    public function html(string $html): string
    {
        if (trim($html) === '') {
            return '';
        }

        $document = new DOMDocument;
        $previous = libxml_use_internal_errors(true);
        $document->loadHTML('<?xml encoding="UTF-8"><div id="__root">'.$html.'</div>', LIBXML_HTML_NOIMPLIED | LIBXML_HTML_NODEFDTD);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        $xpath = new DOMXPath($document);

        foreach (self::REMOVED_TAGS as $tag) {
            foreach (iterator_to_array($xpath->query('//'.$tag) ?: []) as $node) {
                $node->parentNode?->removeChild($node);
            }
        }

        foreach (iterator_to_array($xpath->query('//*') ?: []) as $element) {
            if ($element instanceof DOMElement) {
                $this->cleanAttributes($element);
            }
        }

        $root = $document->getElementById('__root');
        $output = '';

        foreach ($root->childNodes ?? [] as $child) {
            $output .= $document->saveHTML($child);
        }

        return $output;
    }

    public function css(string $css): string
    {
        $css = str_ireplace(['</style', '<style', '<script'], '', $css);
        $css = (string) preg_replace('/@import[^;]*;?/i', '', $css);
        $css = (string) preg_replace('/expression\s*\(|behavior\s*:|-moz-binding\s*:|javascript\s*:/i', '', $css);

        return (string) preg_replace_callback('/url\(\s*([\'"]?)(.*?)\1\s*\)/i', static fn (array $match): string => str_starts_with(strtolower(trim($match[2])), 'data:image/') ? $match[0] : 'none', $css);
    }

    private function cleanAttributes(DOMElement $element): void
    {
        foreach (iterator_to_array($element->attributes ?? []) as $attribute) {
            $name = strtolower($attribute->name);
            $value = strtolower(trim(preg_replace('/[\x00-\x20]+/', '', $attribute->value) ?? ''));

            $unsafe = str_starts_with($name, 'on')
                || $name === 'srcset'
                || $name === 'formaction'
                || ($name === 'src' && ! str_starts_with($value, 'data:image/'))
                || ($name === 'href' && ! preg_match('/^(https?:|mailto:|tel:|#)/', $value))
                || ($name === 'style' && preg_match('/expression\(|javascript:|url\(\s*[\'"]?(?!data:image\/)/', $value) === 1);

            if ($unsafe) {
                $element->removeAttribute($attribute->name);
            }
        }
    }
}
