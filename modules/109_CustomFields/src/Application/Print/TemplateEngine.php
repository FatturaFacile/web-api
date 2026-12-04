<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use Carbon\Carbon;
use Throwable;

/**
 * Small, logic-light template language of the print templates, with no way to run code: `{{ invoice.number }}` (HTML escaped), filters
 * `{{ totals.gross | money }}` (money, number, date, upper, lower), loops `{{#each lines as line}}...{{/each}}` and conditions
 * `{{#if path}}...{{else}}...{{/if}}` / `{{#unless path}}...{{/unless}}`. Variables are dotted paths looked up in the data array only; an unknown path
 * prints nothing. Nesting depth and loop length are capped.
 */
final class TemplateEngine
{
    private const int MAX_DEPTH = 10;

    private const int MAX_ITERATIONS = 2000;

    /**
     * @param  array<string, mixed>  $data  document data; `_language` (it|de|fr|en) drives the number and date formats
     */
    public function render(string $template, array $data): string
    {
        $tokens = preg_split('/(\{\{.*?\}\})/s', $template, -1, PREG_SPLIT_DELIM_CAPTURE | PREG_SPLIT_NO_EMPTY) ?: [];
        $position = 0;
        $tree = $this->parse($tokens, $position, null, 0);

        return $this->output($tree['nodes'], $data, 0);
    }

    /**
     * Parses the tokens up to the closing tag of the current block. `else` holds the nodes after an `{{else}}` of an `if`.
     *
     * @param  list<string>  $tokens
     * @return array{nodes: list<array<string, mixed>>, else: list<array<string, mixed>>}
     */
    private function parse(array $tokens, int &$position, ?string $closing, int $depth): array
    {
        $nodes = [];
        $else = [];
        $inElse = false;

        if ($depth > self::MAX_DEPTH) {
            return ['nodes' => [], 'else' => []];
        }

        while ($position < count($tokens)) {
            $token = $tokens[$position++];
            $node = null;

            if (! str_starts_with($token, '{{') || ! str_ends_with($token, '}}')) {
                $node = ['t' => 'text', 'v' => $token];
            } else {
                $inner = trim(substr($token, 2, -2));

                if (preg_match('/^#(each|if|unless)\s+(.+)$/s', $inner, $match) === 1) {
                    $block = $this->parse($tokens, $position, $match[1], $depth + 1);
                    $node = ['t' => $match[1], 'expr' => trim($match[2]), 'body' => $block['nodes'], 'else' => $block['else']];
                } elseif ($inner === 'else' && $closing === 'if') {
                    $inElse = true;

                    continue;
                } elseif ($closing !== null && $inner === '/'.$closing) {
                    break;
                } else {
                    $node = ['t' => 'var', 'expr' => $inner];
                }
            }

            if ($inElse) {
                $else[] = $node;
            } else {
                $nodes[] = $node;
            }
        }

        return ['nodes' => $nodes, 'else' => $else];
    }

    /**
     * @param  list<array<string, mixed>>  $nodes
     * @param  array<string, mixed>  $data
     */
    private function output(array $nodes, array $data, int $depth): string
    {
        $html = '';

        foreach ($nodes as $node) {
            switch ($node['t']) {
                case 'text':
                    $html .= $node['v'];
                    break;
                case 'var':
                    $html .= e($this->variable((string) $node['expr'], $data));
                    break;
                case 'if':
                case 'unless':
                    $truthy = $this->truthy($this->lookup($node['expr'], $data));
                    $show = $node['t'] === 'if' ? $truthy : ! $truthy;
                    $html .= $this->output($show ? $node['body'] : $node['else'], $data, $depth + 1);
                    break;
                case 'each':
                    $html .= $this->loop((string) $node['expr'], $node['body'], $data, $depth);
                    break;
            }
        }

        return $html;
    }

    /**
     * @param  list<array<string, mixed>>  $body
     * @param  array<string, mixed>  $data
     */
    private function loop(string $expression, array $body, array $data, int $depth): string
    {
        $alias = 'this';

        if (preg_match('/^(.+?)\s+as\s+([A-Za-z_][A-Za-z0-9_]*)$/', $expression, $match) === 1) {
            $expression = $match[1];
            $alias = $match[2];
        }

        $items = $this->lookup(trim($expression), $data);
        $html = '';
        $index = 0;

        foreach (is_array($items) ? $items : [] as $item) {
            if ($index >= self::MAX_ITERATIONS) {
                break;
            }

            $html .= $this->output($body, [...$data, $alias => $item, 'index' => $index + 1], $depth + 1);
            $index++;
        }

        return $html;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function variable(string $expression, array $data): string
    {
        $parts = array_map('trim', explode('|', $expression));
        $value = $this->lookup(array_shift($parts), $data);

        foreach ($parts as $filter) {
            $value = $this->applyFilter($filter, $value, $data);
        }

        return is_scalar($value) ? (string) $value : '';
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function applyFilter(string $filter, mixed $value, array $data): mixed
    {
        $language = (string) ($data['_language'] ?? 'en');

        return match ($filter) {
            'money' => is_numeric($value) ? $this->number((float) $value, 2, $language).' '.($data['document']['currency'] ?? '') : '',
            'number' => is_numeric($value) ? $this->number((float) $value, floor((float) $value) === (float) $value ? 0 : 2, $language) : '',
            'date' => $this->date($value, $language),
            'upper' => is_scalar($value) ? mb_strtoupper((string) $value) : '',
            'lower' => is_scalar($value) ? mb_strtolower((string) $value) : '',
            default => $value,
        };
    }

    private function number(float $value, int|float $decimals, string $language): string
    {
        [$thousands, $decimal] = match ($language) {
            'en' => [',', '.'],
            'fr' => ["\u{202F}", ','],
            default => ['.', ','],
        };

        return number_format($value, (int) $decimals, $decimal, $thousands);
    }

    private function date(mixed $value, string $language): string
    {
        if (! is_scalar($value) || $value === '') {
            return '';
        }

        try {
            return Carbon::parse((string) $value)->format($language === 'en' ? 'Y-m-d' : 'd.m.Y');
        } catch (Throwable) {
            return '';
        }
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function lookup(string $path, array $data): mixed
    {
        $value = $data;

        foreach (explode('.', $path) as $segment) {
            if (is_array($value) && array_key_exists($segment, $value)) {
                $value = $value[$segment];
            } elseif (is_object($value) && isset($value->{$segment}) && ! str_starts_with($segment, '_')) {
                $value = $value->{$segment};
            } else {
                return null;
            }
        }

        return $value;
    }

    private function truthy(mixed $value): bool
    {
        if (is_array($value)) {
            return $value !== [];
        }

        return ! in_array($value, [null, false, '', 0, 0.0, '0', '0.00'], true);
    }
}
