<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;
use Modules\PrintDesigner\Domain\Support\BindingText;
use Modules\PrintDesigner\Domain\Support\LayoutWalker;

/**
 * ESC/POS byte stream for 80 mm thermal receipts and tickets: 48 columns of font A (the printable 72 mm), the elements in reading order (top to bottom, then
 * left to right), alignment, bold and double size from the style, Code 128 and QR through the native `GS k` and `GS ( k` commands, a partial cut at the end.
 * Text is sent in code page 858 (the Euro sign included).
 */
final class EscPosRenderer
{
    private const int COLUMNS = 48;

    private const string ESC = "\x1B";

    private const string GS = "\x1D";

    public function __construct(private readonly ValueResolver $values = new ValueResolver) {}

    public function render(TemplateDraft $template, RenderContext $context, string $filename): RenderedOutput
    {
        $data = $context->document->data;
        $data['Page'] = ['Number' => 1, 'Total' => 1, 'BroughtForwardLabel' => '', 'CarriedForwardLabel' => ''];
        $elements = LayoutWalker::elements($template->layout);
        usort($elements, static fn (array $a, array $b): int => [(float) ($a['y'] ?? 0), (float) ($a['x'] ?? 0)] <=> [(float) ($b['y'] ?? 0), (float) ($b['x'] ?? 0)]);

        $out = self::ESC.'@'.self::ESC.'t'."\x13";

        foreach ($elements as $element) {
            $out .= $this->element($element, $data, $context);
        }

        $out .= "\n\n\n".self::GS.'V'."\x42\x00";

        return new RenderedOutput(OutputFormat::ESCPOS, $out, 1, $context->labels->language, $filename.'.bin');
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function element(array $element, array $data, RenderContext $context): string
    {
        if (! $context->evaluator->isVisible(isset($element['visible_if']) ? (string) $element['visible_if'] : null, $data)) {
            return '';
        }

        return match ((string) $element['type']) {
            'text', 'legal_footer' => $this->block($element, $this->values->interpolate((string) ($element['content'] ?? ($element['type'] === 'legal_footer' ? '{{Legal.CourtesyDisclaimer}}' : '')), $data, $context)),
            'rich_text' => $this->block($element, trim(html_entity_decode(strip_tags((string) preg_replace('~<(br|/p|/li)\s*/?>~i', "\n", $this->values->interpolate((string) ($element['content'] ?? ''), $data, $context))), ENT_QUOTES | ENT_HTML5, 'UTF-8'))),
            'field' => $this->block($element, $this->values->field($element, $data, $context)),
            'page_number' => $this->block($element, $context->labels->get('page_x_of_y', ['page' => 1, 'total' => 1])),
            'divider' => str_repeat('-', self::COLUMNS)."\n",
            'barcode', 'qr_code' => $this->code($element, $data, $context),
            'table' => $this->table($element, $context),
            'container' => $this->container($element, $data, $context),
            'signature_box' => "\n".str_repeat('_', 30)."\n".$this->text($context->labels->get('signature_'.(in_array($element['role'] ?? '', ['carrier', 'driver', 'recipient'], true) ? $element['role'] : 'recipient')))."\n",
            default => '',
        };
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function block(array $element, string $text): string
    {
        if (trim($text) === '') {
            return '';
        }

        $style = is_array($element['style'] ?? null) ? $element['style'] : [];
        $large = is_numeric($style['font_size_pt'] ?? null) && (float) $style['font_size_pt'] >= 14;
        $columns = $large ? intdiv(self::COLUMNS, 2) : self::COLUMNS;
        $align = match ($style['text_align'] ?? 'left') {
            'center' => 1,
            'right' => 2,
            default => 0,
        };
        $out = self::ESC.'a'.chr($align).self::ESC.'E'.chr(($style['font_weight'] ?? 'normal') === 'bold' ? 1 : 0).self::GS.'!'.chr($large ? 0x11 : 0x00);

        foreach (explode("\n", wordwrap($text, $columns, "\n", true)) as $line) {
            $out .= $this->text($line)."\n";
        }

        return $out.self::ESC.'E'."\x00".self::GS.'!'."\x00".self::ESC.'a'."\x00";
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function code(array $element, array $data, RenderContext $context): string
    {
        $symbology = ($element['type'] ?? '') === 'qr_code' ? 'qr' : (string) ($element['barcode']['symbology'] ?? 'code128');
        $value = $this->values->interpolate((string) ($element['barcode']['value'] ?? ($element['content'] ?? '')), $data, $context);

        if ($value === '') {
            return '';
        }

        $out = self::ESC.'a'."\x01";

        if ($symbology === 'qr') {
            $payload = substr($value, 0, 400);
            $length = strlen($payload) + 3;
            $out .= self::GS.'(k'."\x04\x00\x31\x41\x32\x00".self::GS.'(k'."\x03\x00\x31\x43\x06".self::GS.'(k'."\x03\x00\x31\x45\x31"
                .self::GS.'(k'.chr($length % 256).chr(intdiv($length, 256))."\x31\x50\x30".$payload.self::GS.'(k'."\x03\x00\x31\x51\x30";
        } elseif ($symbology === 'ean13') {
            $digits = substr(preg_replace('/\D/', '', $value) ?? '', 0, 12);
            $out .= self::GS.'h'."\x50".self::GS.'w'."\x02".self::GS.'H'."\x02".self::GS.'k'."\x02".str_pad($digits, 12, '0', STR_PAD_LEFT)."\x00";
        } else {
            $payload = '{B'.substr(preg_replace('/[^\x20-\x7E]/', '', $value) ?? '', 0, 60);
            $out .= self::GS.'h'."\x50".self::GS.'w'."\x02".self::GS.'H'."\x02".self::GS.'k'."\x49".chr(strlen($payload)).$payload;
        }

        return $out."\n".self::ESC.'a'."\x00";
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function table(array $element, RenderContext $context): string
    {
        $table = is_array($element['table'] ?? null) ? $element['table'] : [];
        $columns = array_values(array_filter((array) ($table['columns'] ?? []), 'is_array'));
        $source = ($table['source'] ?? 'Lines') === 'VatRows' ? $context->document->vatRows : $context->document->lines;
        $total = max(1.0, array_sum(array_map(static fn (array $column): float => is_numeric($column['width'] ?? null) ? (float) $column['width'] : 20.0, $columns)));
        $widths = array_map(static fn (array $column): int => max(3, (int) floor(self::COLUMNS * (is_numeric($column['width'] ?? null) ? (float) $column['width'] : 20.0) / $total)), $columns);
        $line = function (array $cells) use ($columns, $widths): string {
            $out = '';

            foreach ($columns as $index => $column) {
                $cell = mb_substr($cells[$index] ?? '', 0, $widths[$index] - 1);
                $pad = $widths[$index] - mb_strlen($cell);
                $out .= ($column['align'] ?? 'left') === 'right' ? str_repeat(' ', $pad).$cell : $cell.str_repeat(' ', $pad);
            }

            return $this->text(rtrim($out))."\n";
        };

        $out = $line(array_map(fn (array $column): string => isset($column['label_key']) ? $context->labels->column((string) $column['label_key']) : (string) ($column['label'] ?? ''), $columns)).str_repeat('-', self::COLUMNS)."\n";

        foreach ($source as $row) {
            $merged = array_merge($context->document->data, $row);
            $out .= $line(array_map(function (array $column) use ($merged, $context): string {
                $path = BindingText::strip((string) ($column['key'] ?? ''));

                return $context->formatter->apply($this->values->raw($path, $merged), is_array($column['format'] ?? null) ? $column['format'] : ($context->fieldFormats[$path] ?? []), $context->document->currency);
            }, $columns));
        }

        return $out;
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function container(array $element, array $data, RenderContext $context): string
    {
        $out = '';

        foreach ((array) ($element['children'] ?? []) as $child) {
            if (is_array($child)) {
                $out .= $this->element($child, $data, $context);
            }
        }

        return $out;
    }

    /** UTF-8 to code page 858 (850 plus the Euro sign at 0xD5). */
    private function text(string $text): string
    {
        $parts = array_map(static fn (string $part): string => (string) mb_convert_encoding($part, 'CP850', 'UTF-8'), explode('€', $text));

        return implode("\xD5", $parts);
    }
}
