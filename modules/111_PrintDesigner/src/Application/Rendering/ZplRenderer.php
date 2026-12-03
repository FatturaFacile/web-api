<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\OutputFormat;
use Modules\PrintDesigner\Domain\Support\BindingText;
use Modules\PrintDesigner\Domain\Support\LayoutWalker;

/**
 * Native ZPL II output for thermal label printers (Zebra): the millimetre canvas is mapped to dots at 203, 300 or 600 dpi (`layout.zpl.dpi`, default 203) and
 * every element becomes its field commands: text blocks `^FO ^A0 ^FB ^FD`, Code 128 `^BC`, EAN-13 `^BE`, QR `^BQ`, boxes and lines `^GB`, logos `^GFA`.
 * The program is UTF-8 (`^CI28`) and runs from `^XA` to `^XZ`.
 */
final class ZplRenderer
{
    private const float PT_MM = 0.3528;

    private const int MAX_GRAPHIC_PIXELS = 640000;

    public function __construct(private readonly ValueResolver $values = new ValueResolver) {}

    public function render(TemplateDraft $template, RenderContext $context, string $filename): RenderedOutput
    {
        $geometry = $template->geometry();
        $dpi = in_array($template->layout['zpl']['dpi'] ?? 203, [203, 300, 600], true) ? (int) $template->layout['zpl']['dpi'] : 203;
        $dotsPerMm = $dpi / 25.4;
        $data = $context->document->data;
        $data['Page'] = ['Number' => 1, 'Total' => 1, 'BroughtForwardLabel' => '', 'CarriedForwardLabel' => ''];
        $elements = LayoutWalker::elements($template->layout);
        usort($elements, static fn (array $a, array $b): int => (int) ($a['z_index'] ?? 0) <=> (int) ($b['z_index'] ?? 0));

        $lines = ['^XA', '^CI28', '^PW'.(int) round($geometry->width * $dotsPerMm), '^LL'.(int) round($geometry->height * $dotsPerMm), '^LH0,0'];

        foreach ($elements as $element) {
            array_push($lines, ...$this->element($element, 0.0, 0.0, $dotsPerMm, $dpi, $data, $context));
        }

        $lines[] = '^XZ';

        return new RenderedOutput(OutputFormat::ZPL, implode("\n", $lines)."\n", 1, $context->labels->language, $filename.'.zpl');
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     * @return list<string>
     */
    private function element(array $element, float $offsetX, float $offsetY, float $dpmm, int $dpi, array $data, RenderContext $context): array
    {
        if (! $context->evaluator->isVisible(isset($element['visible_if']) ? (string) $element['visible_if'] : null, $data)) {
            return [];
        }

        $x = $offsetX + (float) ($element['x'] ?? 0);
        $y = $offsetY + (float) ($element['y'] ?? 0);
        $width = (float) ($element['width'] ?? 0);
        $height = (float) ($element['height'] ?? 0);
        $origin = '^FO'.$this->dots($x, $dpmm).','.$this->dots($y, $dpmm);

        return match ((string) $element['type']) {
            'text', 'field', 'legal_footer', 'rich_text' => $this->text($element, $origin, $width, $height, $dpmm, $data, $context),
            'page_number' => [$origin.'^A0N,'.$this->font($element, $dpmm).','.$this->font($element, $dpmm).'^FD'.$this->safe($context->labels->get('page_x_of_y', ['page' => 1, 'total' => 1])).'^FS'],
            'barcode', 'qr_code' => $this->code($element, $origin, $width, $height, $dpmm, $data, $context),
            'divider' => [$origin.($this->vertical($element) ? '^GB2,'.$this->dots($height, $dpmm).',2' : '^GB'.$this->dots($width, $dpmm).',2,2').'^FS'],
            'signature_box' => $this->signature($element, $origin, $x, $y, $width, $height, $dpmm, $context),
            'image' => $this->image($element, $origin, $width, $height, $dpmm, $data),
            'container' => $this->container($element, $x, $y, $dpmm, $dpi, $data, $context),
            'table' => $this->table($element, $x, $y, $height, $dpmm, $context),
            default => [],
        };
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     * @return list<string>
     */
    private function text(array $element, string $origin, float $width, float $height, float $dpmm, array $data, RenderContext $context): array
    {
        $text = match ((string) $element['type']) {
            'field' => $this->values->field($element, $data, $context),
            'legal_footer' => $this->values->interpolate((string) ($element['content'] ?? '{{Legal.CourtesyDisclaimer}}'), $data, $context),
            'rich_text' => trim(html_entity_decode(strip_tags((string) preg_replace('~<(br|/p|/li)\s*/?>~i', "\n", $this->values->interpolate((string) ($element['content'] ?? ''), $data, $context))), ENT_QUOTES | ENT_HTML5, 'UTF-8')),
            default => $this->values->interpolate((string) ($element['content'] ?? ''), $data, $context),
        };

        if (trim($text) === '') {
            return [];
        }

        $style = is_array($element['style'] ?? null) ? $element['style'] : [];
        $pt = is_numeric($style['font_size_pt'] ?? null) ? (float) $style['font_size_pt'] : 10.0;
        $lineMm = $pt * self::PT_MM * (is_numeric($style['line_height'] ?? null) ? (float) $style['line_height'] : 1.2);
        $maxLines = max(1, (int) floor($height / max($lineMm, 0.1)));
        $align = match ($style['text_align'] ?? 'left') {
            'center' => 'C',
            'right' => 'R',
            'justify' => 'J',
            default => 'L',
        };
        $font = $this->font($element, $dpmm);

        return [$origin.'^A0N,'.$font.','.$font.'^FB'.$this->dots($width, $dpmm).','.$maxLines.',0,'.$align.',0^FD'.$this->safe($text).'^FS'];
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     * @return list<string>
     */
    private function code(array $element, string $origin, float $width, float $height, float $dpmm, array $data, RenderContext $context): array
    {
        $symbology = ($element['type'] ?? '') === 'qr_code' ? 'qr' : (string) ($element['barcode']['symbology'] ?? 'code128');
        $value = $this->values->interpolate((string) ($element['barcode']['value'] ?? ($element['content'] ?? '')), $data, $context);

        if ($value === '') {
            return [];
        }

        if ($symbology === 'qr') {
            $magnification = max(1, min(10, (int) round(min($width, $height) * $dpmm / 30)));

            return [$origin.'^BQN,2,'.$magnification.'^FDMA,'.$this->safe($value).'^FS'];
        }

        $barHeight = max(20, $this->dots($height, $dpmm));
        $module = $dpmm >= 11 ? 3 : 2;

        if ($symbology === 'ean13') {
            return [$origin.'^BY'.$module.',3,'.$barHeight.'^BEN,'.$barHeight.',Y,N^FD'.preg_replace('/\D/', '', $value).'^FS'];
        }

        return [$origin.'^BY'.$module.',3,'.$barHeight.'^BCN,'.$barHeight.',Y,N,N^FD'.$this->safe($value).'^FS'];
    }

    /**
     * @param  array<string, mixed>  $element
     * @return list<string>
     */
    private function signature(array $element, string $origin, float $x, float $y, float $width, float $height, float $dpmm, RenderContext $context): array
    {
        $role = in_array($element['role'] ?? '', ['carrier', 'driver', 'recipient'], true) ? (string) $element['role'] : 'recipient';

        return [
            $origin.'^GB'.$this->dots($width, $dpmm).','.$this->dots($height, $dpmm).',2^FS',
            '^FO'.$this->dots($x + 1, $dpmm).','.$this->dots($y + max(0.0, $height - 4), $dpmm).'^A0N,18,18^FD'.$this->safe($context->labels->get('signature_'.$role)).'^FS',
        ];
    }

    /**
     * A logo as a monochrome graphic field.
     *
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     * @return list<string>
     */
    private function image(array $element, string $origin, float $width, float $height, float $dpmm, array $data): array
    {
        $uri = match ((string) ($element['image']['source'] ?? 'letterhead_logo')) {
            'letterhead_logo' => $data['Brand']['Logo'] ?? null,
            'letterhead_secondary_logo' => $data['Brand']['SecondaryLogo'] ?? null,
            default => $element['image']['url'] ?? null,
        };

        if (! is_string($uri) || ! str_starts_with($uri, 'data:image/') || str_contains($uri, 'svg')) {
            return [];
        }

        $pixelsWide = max(8, $this->dots($width, $dpmm));
        $pixelsHigh = max(8, $this->dots($height, $dpmm));

        if ($pixelsWide * $pixelsHigh > self::MAX_GRAPHIC_PIXELS) {
            return [];
        }

        $source = @imagecreatefromstring((string) base64_decode((string) substr($uri, (int) strpos($uri, ',') + 1), true));

        if ($source === false) {
            return [];
        }

        $canvas = imagecreatetruecolor($pixelsWide, $pixelsHigh);
        imagefill($canvas, 0, 0, (int) imagecolorallocate($canvas, 255, 255, 255));
        imagecopyresampled($canvas, $source, 0, 0, 0, 0, $pixelsWide, $pixelsHigh, imagesx($source), imagesy($source));
        $bytesPerRow = (int) ceil($pixelsWide / 8);
        $hex = '';

        for ($row = 0; $row < $pixelsHigh; $row++) {
            for ($byte = 0; $byte < $bytesPerRow; $byte++) {
                $bits = 0;

                for ($bit = 0; $bit < 8; $bit++) {
                    $column = $byte * 8 + $bit;

                    if ($column < $pixelsWide) {
                        $rgb = imagecolorat($canvas, $column, $row);
                        $luminance = (0.299 * (($rgb >> 16) & 0xFF)) + (0.587 * (($rgb >> 8) & 0xFF)) + (0.114 * ($rgb & 0xFF));
                        $bits |= $luminance < 128 ? (0x80 >> $bit) : 0;
                    }
                }

                $hex .= strtoupper(str_pad(dechex($bits), 2, '0', STR_PAD_LEFT));
            }
        }

        $total = $bytesPerRow * $pixelsHigh;

        return [$origin.'^GFA,'.$total.','.$total.','.$bytesPerRow.','.$hex.'^FS'];
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     * @return list<string>
     */
    private function container(array $element, float $x, float $y, float $dpmm, int $dpi, array $data, RenderContext $context): array
    {
        $lines = [];

        foreach ((array) ($element['children'] ?? []) as $child) {
            if (is_array($child)) {
                array_push($lines, ...$this->element($child, $x, $y, $dpmm, $dpi, $data, $context));
            }
        }

        return $lines;
    }

    /**
     * A table prints as text rows (header, then the rows that fit the height of the element).
     *
     * @param  array<string, mixed>  $element
     * @return list<string>
     */
    private function table(array $element, float $x, float $y, float $height, float $dpmm, RenderContext $context): array
    {
        $table = is_array($element['table'] ?? null) ? $element['table'] : [];
        $columns = array_values(array_filter((array) ($table['columns'] ?? []), 'is_array'));
        $rowHeight = is_numeric($table['row_height'] ?? null) ? max(2.0, (float) $table['row_height']) : 6.0;
        $source = ($table['source'] ?? 'Lines') === 'VatRows' ? $context->document->vatRows : $context->document->lines;
        $font = $this->font($element, $dpmm);
        $lines = [];
        $cursor = $y;
        $emit = function (array $cells) use (&$lines, &$cursor, $columns, $x, $dpmm, $font, $rowHeight): void {
            $left = $x;

            foreach ($columns as $index => $column) {
                $width = is_numeric($column['width'] ?? null) ? (float) $column['width'] : 20.0;
                $lines[] = '^FO'.$this->dots($left, $dpmm).','.$this->dots($cursor, $dpmm).'^A0N,'.$font.','.$font.'^FB'.$this->dots($width, $dpmm).',1,0,'.(($column['align'] ?? 'left') === 'right' ? 'R' : 'L').',0^FD'.$this->safe($cells[$index] ?? '').'^FS';
                $left += $width;
            }

            $cursor += $rowHeight;
        };

        $emit(array_map(fn (array $column): string => isset($column['label_key']) ? $context->labels->column((string) $column['label_key']) : (string) ($column['label'] ?? ''), $columns));

        foreach ($source as $row) {
            if ($cursor + $rowHeight > $y + $height) {
                break;
            }

            $merged = array_merge($context->document->data, $row);
            $emit(array_map(function (array $column) use ($merged, $context): string {
                $path = BindingText::strip((string) ($column['key'] ?? ''));

                return $context->formatter->apply($this->values->raw($path, $merged), is_array($column['format'] ?? null) ? $column['format'] : ($context->fieldFormats[$path] ?? []), $context->document->currency);
            }, $columns));
        }

        return $lines;
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function font(array $element, float $dpmm): int
    {
        $pt = is_array($element['style'] ?? null) && is_numeric($element['style']['font_size_pt'] ?? null) ? (float) $element['style']['font_size_pt'] : 10.0;

        return max(8, (int) round($pt * self::PT_MM * $dpmm));
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function vertical(array $element): bool
    {
        return ($element['divider']['orientation'] ?? 'horizontal') === 'vertical';
    }

    private function dots(float $mm, float $dpmm): int
    {
        return (int) round($mm * $dpmm);
    }

    /** `^` and `~` start ZPL commands, a line feed inside a block is `\&`. */
    private function safe(string $text): string
    {
        return str_replace(["\r\n", "\n", '^', '~'], ['\\&', '\\&', ' ', ' '], $text);
    }
}
