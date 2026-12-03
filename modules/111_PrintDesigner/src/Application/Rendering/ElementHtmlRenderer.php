<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Domain\Support\BindingText;

/**
 * Renders one layout element as HTML positioned in millimetres. Every value is escaped; rich text is reduced to a closed tag list without attributes.
 */
final class ElementHtmlRenderer
{
    private const string RICH_TAGS = '<b><strong><i><em><u><br><p><ul><ol><li><span><h1><h2><h3><h4><table><tr><td><th>';

    public function __construct(private readonly CodeImages $codes, private readonly ValueResolver $values = new ValueResolver) {}

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data  the document data with the `Page` values of the page being rendered
     */
    public function render(array $element, array $data, RenderContext $context, ?float $yOverride = null): string
    {
        if (! $context->evaluator->isVisible(isset($element['visible_if']) ? (string) $element['visible_if'] : null, $data)) {
            return '';
        }

        $type = (string) $element['type'];

        if ($type === 'swiss_qr_bill') {
            return $this->qrBill($element, $context);
        }

        $inner = match ($type) {
            'text' => nl2br($this->e($this->values->interpolate((string) ($element['content'] ?? ''), $data, $context))),
            'rich_text' => $this->interpolateRich((string) ($element['content'] ?? ''), $data, $context),
            'field' => $this->e($this->values->field($element, $data, $context)),
            'legal_footer' => nl2br($this->e($this->values->interpolate((string) ($element['content'] ?? '{{Legal.CourtesyDisclaimer}}'), $data, $context))),
            'page_number' => $this->e($context->labels->get('page_x_of_y', ['page' => (int) ($data['Page']['Number'] ?? 1), 'total' => (int) ($data['Page']['Total'] ?? 1)])),
            'image' => $this->image($element, $data),
            'barcode', 'qr_code' => $this->code($element, $data, $context),
            'container' => $this->container($element, $data, $context),
            'signature_box' => $this->signature($element, $context),
            'divider' => '',
            default => '',
        };

        return '<div class="el el-'.$type.'" data-id="'.$this->e((string) ($element['id'] ?? '')).'" style="'.$this->style($element, $yOverride).'">'.$inner.'</div>';
    }

    /**
     * The Swiss payment part: unscaled 210 x 105 mm at the position of the element (the bottom of the sheet).
     *
     * @param  array<string, mixed>  $element
     */
    private function qrBill(array $element, RenderContext $context): string
    {
        $bill = $context->document->qrBill;

        if ($bill === null) {
            throw PrintDesignerException::because('qr_bill_data_unavailable');
        }

        $zone = $context->zone(ZoneType::SWISS_QR_BILL);
        $config = is_array($element['qr_bill'] ?? null) ? $element['qr_bill'] : [];
        $config['font_family'] = $zone === null ? ($config['font_family'] ?? 'Liberation Sans') : $zone->enforcedFont;
        $scissors = $zone === null ? (bool) ($config['perforation_scissors_line'] ?? true) : $zone->perforationScissorsLine;

        return $context->slip->render($bill, $context->labels, $config, (float) ($element['x'] ?? 0), (float) ($element['y'] ?? 192), $scissors);
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function style(array $element, ?float $yOverride): string
    {
        $style = is_array($element['style'] ?? null) ? $element['style'] : [];
        $family = (string) ($style['font_family'] ?? 'Arial');
        $stack = match ($family) {
            'Times New Roman' => "'Times New Roman', Times, serif",
            'Courier New' => "'Courier New', Courier, monospace",
            'DejaVu Sans' => "'DejaVu Sans', sans-serif",
            'Liberation Sans' => "'Liberation Sans', Arial, Helvetica, sans-serif",
            'Helvetica' => 'Helvetica, Arial, sans-serif',
            default => 'Arial, Helvetica, sans-serif',
        };
        $css = [
            'position:absolute',
            'left:'.$this->mm((float) ($element['x'] ?? 0)),
            'top:'.$this->mm($yOverride ?? (float) ($element['y'] ?? 0)),
            'width:'.$this->mm((float) ($element['width'] ?? 0)),
            'height:'.$this->mm((float) ($element['height'] ?? 0)),
            'overflow:hidden',
            'z-index:'.(int) ($element['z_index'] ?? 0),
            'font-family:'.$stack,
            'font-size:'.$this->number($style['font_size_pt'] ?? 10).'pt',
            'font-weight:'.(($style['font_weight'] ?? 'normal') === 'bold' ? 'bold' : 'normal'),
            'font-style:'.(($style['font_style'] ?? 'normal') === 'italic' ? 'italic' : 'normal'),
            'text-align:'.(in_array($style['text_align'] ?? 'left', ['left', 'center', 'right', 'justify'], true) ? $style['text_align'] ?? 'left' : 'left'),
            'line-height:'.$this->number($style['line_height'] ?? 1.2),
            'color:'.$this->color($style['color'] ?? null, '#000000'),
        ];

        if (($style['background'] ?? null) !== null) {
            $css[] = 'background:'.$this->color($style['background'], '#ffffff');
        }

        $border = (float) ($style['border_width_mm'] ?? 0);

        if ($border > 0) {
            $css[] = 'border:'.$this->mm($border).' solid '.$this->color($style['border_color'] ?? null, '#000000');
        }

        if (($element['type'] ?? '') === 'divider') {
            $vertical = ($element['divider']['orientation'] ?? 'horizontal') === 'vertical';
            $css[] = $vertical ? 'border-left:0.2mm solid '.$this->color($style['color'] ?? null, '#000000') : 'border-top:0.2mm solid '.$this->color($style['color'] ?? null, '#000000');
        }

        return implode(';', $css);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function interpolateRich(string $html, array $data, RenderContext $context): string
    {
        $clean = (string) preg_replace('/<(\w+)\s[^>]*>/', '<$1>', strip_tags($html, self::RICH_TAGS));

        return BindingText::replace($clean, fn (string $path): string => $this->e($this->values->formatted($path, $data, $context)));
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function image(array $element, array $data): string
    {
        $source = (string) ($element['image']['source'] ?? 'letterhead_logo');
        $uri = match ($source) {
            'letterhead_logo' => $data['Brand']['Logo'] ?? null,
            'letterhead_secondary_logo' => $data['Brand']['SecondaryLogo'] ?? null,
            default => is_string($element['image']['url'] ?? null) && str_starts_with($element['image']['url'], 'data:image/') ? $element['image']['url'] : null,
        };

        return is_string($uri) && str_starts_with($uri, 'data:image/')
            ? '<img src="'.$this->e($uri).'" style="max-width:100%;max-height:100%;" alt="">'
            : '';
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function code(array $element, array $data, RenderContext $context): string
    {
        $symbology = ($element['type'] ?? '') === 'qr_code' ? 'qr' : (string) ($element['barcode']['symbology'] ?? 'code128');
        $value = $this->values->interpolate((string) ($element['barcode']['value'] ?? ($element['content'] ?? '')), $data, $context);
        $uri = $this->codes->barcode($value, $symbology);

        return $uri === null ? '' : '<img src="'.$this->e($uri).'" style="width:100%;height:100%;" alt="">';
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function container(array $element, array $data, RenderContext $context): string
    {
        $html = '';

        foreach ((array) ($element['children'] ?? []) as $child) {
            if (is_array($child)) {
                $html .= $this->render($child, $data, $context);
            }
        }

        return $html;
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function signature(array $element, RenderContext $context): string
    {
        $role = in_array($element['role'] ?? '', ['carrier', 'driver', 'recipient'], true) ? (string) $element['role'] : 'recipient';

        return '<div style="position:absolute;left:0;right:0;bottom:0;border-top:0.2mm solid #000;padding-top:0.5mm;font-size:7pt;">'.$this->e($context->labels->get('signature_'.$role)).'</div>';
    }

    public function e(string $value): string
    {
        return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }

    private function mm(float $value): string
    {
        return rtrim(rtrim(number_format($value, 3, '.', ''), '0'), '.').'mm';
    }

    private function number(mixed $value): string
    {
        return is_numeric($value) ? rtrim(rtrim(number_format((float) $value, 3, '.', ''), '0'), '.') : '10';
    }

    private function color(mixed $value, string $default): string
    {
        return is_string($value) && preg_match('/^#[0-9A-Fa-f]{3,8}$/', $value) === 1 ? $value : $default;
    }
}
