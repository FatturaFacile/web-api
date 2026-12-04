<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Rendering;

use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Domain\Enums\ZoneType;
use Modules\PrintDesigner\Domain\Services\Render\PaginationSpec;
use Modules\PrintDesigner\Domain\Services\Render\RowMeasurer;
use Modules\PrintDesigner\Domain\Services\Render\TablePaginator;
use Modules\PrintDesigner\Domain\Support\BindingText;
use Modules\PrintDesigner\Domain\Support\LayoutWalker;

/**
 * Lays a template out on pages and produces the HTML the PDF engine prints.
 *
 * The first line-items table flows over as many pages as needed: repeated header, "brought forward" and "carried forward" rows with the running total,
 * `Page X of Y`. Elements with `flow: after_table` follow the table on the last page. When a Swiss QR-bill is on the sheet, the last page ends 105 mm above
 * the bottom: a table that reaches into that area pushes the totals and the payment part to a clean new last page, so the 210 x 105 mm slip is never scaled.
 */
final class HtmlLayoutComposer
{
    private const float GAP = 2.0;

    public function __construct(private readonly ElementHtmlRenderer $elements, private readonly TablePaginator $paginator = new TablePaginator, private readonly ValueResolver $values = new ValueResolver) {}

    public function compose(TemplateDraft $template, RenderContext $context): ComposedDocument
    {
        $geometry = $template->geometry();
        $data = $context->document->data;
        $all = LayoutWalker::elements($template->layout);
        usort($all, static fn (array $a, array $b): int => (int) ($a['z_index'] ?? 0) <=> (int) ($b['z_index'] ?? 0));
        $visible = array_values(array_filter($all, fn (array $element): bool => $context->evaluator->isVisible(isset($element['visible_if']) ? (string) $element['visible_if'] : null, $data)));

        $table = null;

        foreach ($visible as $element) {
            if (($element['type'] ?? null) === 'table') {
                $table = $element;

                break;
            }
        }

        $footerTops = array_map(static fn (array $element): float => (float) ($element['y'] ?? 0), array_filter($visible, fn (array $element): bool => $this->region($element) === 'footer'));
        $headerBottoms = array_map(static fn (array $element): float => (float) ($element['y'] ?? 0) + (float) ($element['height'] ?? 0), array_filter($visible, fn (array $element): bool => $this->region($element) === 'header'));
        $footerTop = $footerTops === [] ? $geometry->height - 10.0 : min($footerTops);
        $headerBottom = $headerBottoms === [] ? 10.0 : max($headerBottoms);
        $swiss = $template->zone(ZoneType::SWISS_QR_BILL) !== null && $geometry->isPortraitA4();
        $bodyBottom = $footerTop - self::GAP;
        $lastLimit = $swiss ? min($bodyBottom, $geometry->height - ZoneType::QR_BILL_HEIGHT_MM) : $bodyBottom;

        $pages = [['rows' => [], 'brought_forward' => false, 'carried_forward' => false, 'is_last' => true, 'table_top' => 0.0, 'rows_top' => 0.0, 'rows_bottom' => 0.0, 'trailing_top' => null, 'overflow' => false]];
        $tableModel = null;

        if ($table !== null) {
            $tableModel = $this->tableModel($table, $context);
            $tableBottom = (float) $table['y'] + (float) $table['height'];
            $trailing = array_filter($visible, static fn (array $element): bool => ($element['flow'] ?? 'fixed') === 'after_table' && ($element['type'] ?? '') !== 'table');
            $trailingBottom = $trailing === [] ? $tableBottom : max(array_map(static fn (array $element): float => (float) ($element['y'] ?? 0) + (float) ($element['height'] ?? 0), $trailing));
            $spec = new PaginationSpec(
                (float) $table['y'], max($headerBottom + 3.0, 10.0), $bodyBottom, $lastLimit, $tableModel['header_height'],
                $tableModel['repeat_header'], $tableModel['carry'] ? $tableModel['carry_height'] : 0.0, max(0.0, $trailingBottom - $tableBottom),
            );
            $pages = $this->paginator->paginate($tableModel['heights'], $spec);
        }

        $count = count($pages);
        $html = [];
        $consumed = 0;

        foreach ($pages as $index => $page) {
            $number = $index + 1;
            $values = $tableModel['carry_values'] ?? [];
            $page['show_header'] = $number === 1 || ($tableModel['repeat_header'] ?? true);
            $page['carry_before'] = array_sum(array_slice($values, 0, $consumed));
            $page['carry_through'] = $page['carry_before'] + array_sum(array_map(static fn (int $row): float => (float) ($values[$row] ?? 0.0), $page['rows']));
            $consumed += count($page['rows']);
            $pageData = $data;
            $pageData['Page'] = [
                'Number' => $number,
                'Total' => $count,
                'BroughtForwardLabel' => $context->labels->get('brought_forward'),
                'CarriedForwardLabel' => $context->labels->get('carried_forward'),
            ];
            $html[] = $this->page($visible, $table, $tableModel, $page, $number, $count, $pageData, $context, $geometry->width, $geometry->height);
        }

        return new ComposedDocument($this->document($html, $template, $geometry->width, $geometry->height), $count);
    }

    /**
     * @param  list<array<string, mixed>>  $visible
     * @param  array<string, mixed>|null  $table
     * @param  array<string, mixed>|null  $model
     * @param  array<string, mixed>  $page
     * @param  array<string, mixed>  $data
     */
    private function page(array $visible, ?array $table, ?array $model, array $page, int $number, int $count, array $data, RenderContext $context, float $width, float $height): string
    {
        $first = $number === 1;
        $last = $number === $count;
        $body = '';
        $tableBottom = $table === null ? 0.0 : (float) $table['y'] + (float) $table['height'];

        foreach ($visible as $element) {
            $type = (string) $element['type'];
            $region = $this->region($element);
            $repeat = (string) ($element['repeat'] ?? ($region === 'body' ? 'first' : 'all'));

            if ($table !== null && $element === $table) {
                $body .= $this->tableHtml($element, $model ?? [], $page, $number === 1 ? (float) $element['y'] : (float) $page['table_top'], $data, $context);

                continue;
            }

            if ($type === 'swiss_qr_bill') {
                if ($last) {
                    $body .= $this->elements->render($element, $data, $context);
                }

                continue;
            }

            if ($table !== null && ($element['flow'] ?? 'fixed') === 'after_table') {
                if ($last) {
                    $offset = max(0.0, (float) ($element['y'] ?? 0) - $tableBottom);
                    $top = (float) $page['trailing_top'] + $offset;
                    $body .= $type === 'table' ? $this->staticTable($element, $top, $data, $context) : $this->elements->render($element, $data, $context, $top);
                }

                continue;
            }

            if ($type === 'table') {
                if ($first) {
                    $body .= $this->staticTable($element, (float) ($element['y'] ?? 0), $data, $context);
                }

                continue;
            }

            if ($repeat === 'all' || ($repeat === 'first' && $first) || ($repeat === 'last' && $last)) {
                $body .= $this->elements->render($element, $data, $context);
            }
        }

        return '<div class="page" style="position:relative;width:'.$this->mm($width).';height:'.$this->mm($height - 0.5).';overflow:hidden;">'.$body.'</div>';
    }

    /**
     * A secondary table (the VAT breakdown) prints on one page: all its rows, no carry forward.
     *
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $data
     */
    private function staticTable(array $element, float $top, array $data, RenderContext $context): string
    {
        $model = $this->tableModel($element, $context);
        $page = ['rows' => array_keys($model['rows']), 'brought_forward' => false, 'carried_forward' => false, 'carry_before' => 0.0, 'carry_through' => 0.0, 'show_header' => true];

        return $this->tableHtml($element, $model, $page, $top, $data, $context);
    }

    /**
     * @param  array<string, mixed>  $element
     * @return array<string, mixed>
     */
    private function tableModel(array $element, RenderContext $context): array
    {
        $table = is_array($element['table'] ?? null) ? $element['table'] : [];
        $style = is_array($element['style'] ?? null) ? $element['style'] : [];
        $fontPt = is_numeric($style['font_size_pt'] ?? null) ? (float) $style['font_size_pt'] : 9.0;
        $lineHeight = is_numeric($style['line_height'] ?? null) ? (float) $style['line_height'] : 1.2;
        $source = ($table['source'] ?? 'Lines') === 'VatRows' ? $context->document->vatRows : $context->document->lines;
        $columns = array_values(array_filter((array) ($table['columns'] ?? []), 'is_array'));
        $widths = array_map(static fn (array $column): float => is_numeric($column['width'] ?? null) ? (float) $column['width'] : 20.0, $columns);
        $minimum = is_numeric($table['row_height'] ?? null) ? (float) $table['row_height'] : 6.0;
        $rows = [];
        $heights = [];

        foreach ($source as $row) {
            $merged = array_merge($context->document->data, $row);
            $cells = [];

            foreach ($columns as $column) {
                $cells[] = $this->cell($column, $merged, $context);
            }

            $rows[] = $cells;
            $heights[] = RowMeasurer::height($cells, $widths, $fontPt, $lineHeight, $minimum);
        }

        $carryIndex = null;

        foreach ($columns as $index => $column) {
            if (($column['carry_total'] ?? false) === true) {
                $carryIndex = $index;

                break;
            }

            if (($column['format']['type'] ?? ($context->fieldFormats[BindingText::strip((string) ($column['key'] ?? ''))]['type'] ?? null)) === 'currency') {
                $carryIndex = $index;
            }
        }

        $carryValues = [];

        foreach ($source as $position => $row) {
            $carryValues[$position] = $carryIndex === null ? 0.0 : (float) $this->values->raw(BindingText::strip((string) ($columns[$carryIndex]['key'] ?? '')), array_merge($context->document->data, $row));
        }

        return [
            'columns' => $columns, 'widths' => $widths, 'rows' => $rows, 'heights' => $heights, 'font_pt' => $fontPt, 'line_height' => $lineHeight,
            'header_height' => is_numeric($table['header_height'] ?? null) ? (float) $table['header_height'] : 7.0,
            'repeat_header' => (bool) ($table['repeat_header'] ?? true),
            'carry' => (bool) ($table['carry_forward'] ?? true) && $carryIndex !== null,
            'carry_height' => is_numeric($table['carry_forward_height'] ?? null) ? (float) $table['carry_forward_height'] : 6.0,
            'carry_index' => $carryIndex,
            'carry_values' => $carryValues,
        ];
    }

    /**
     * @param  array<string, mixed>  $column
     * @param  array<string, mixed>  $row
     */
    private function cell(array $column, array $row, RenderContext $context): string
    {
        $path = BindingText::strip((string) ($column['key'] ?? ''));
        $format = is_array($column['format'] ?? null) ? $column['format'] : ($context->fieldFormats[$path] ?? []);

        return $context->formatter->apply($this->values->raw($path, $row), $format, $context->document->currency);
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, mixed>  $model
     * @param  array<string, mixed>  $page
     * @param  array<string, mixed>  $data
     */
    private function tableHtml(array $element, array $model, array $page, float $top, array $data, RenderContext $context): string
    {
        $columns = $model['columns'];
        $fontPt = $model['font_pt'];
        $style = is_array($element['style'] ?? null) ? $element['style'] : [];
        $e = $this->elements->e(...);
        $cellStyle = 'padding:0 1mm;overflow:hidden;vertical-align:top;font-size:'.$fontPt.'pt;line-height:'.$model['line_height'].';';
        $align = static fn (array $column): string => 'text-align:'.(in_array($column['align'] ?? 'left', ['left', 'center', 'right'], true) ? $column['align'] ?? 'left' : 'left').';';
        $carryIndex = $model['carry_index'];

        $before = (float) $page['carry_before'];
        $through = (float) $page['carry_through'];
        $rows = '<colgroup>'.implode('', array_map(static fn (float $width): string => '<col style="width:'.$width.'mm">', $model['widths'])).'</colgroup>';

        if ($page['show_header'] ?? true) {
            $rows .= '<tr style="height:'.$model['header_height'].'mm;font-weight:bold;">';

            foreach ($columns as $index => $column) {
                $label = isset($column['label_key']) ? $context->labels->column((string) $column['label_key']) : (string) ($column['label'] ?? '');
                $rows .= '<td style="width:'.$model['widths'][$index].'mm;'.$cellStyle.$align($column).'border-bottom:0.2mm solid #000;">'.$e($label).'</td>';
            }

            $rows .= '</tr>';
        }

        if ($page['brought_forward']) {
            $rows .= $this->carryRow($columns, $carryIndex, $context->labels->get('brought_forward'), $context->formatter->currency($before, $context->document->currency), $cellStyle, $align, $model['carry_height'], $e, $model['widths']);
        }

        foreach ($page['rows'] as $position) {
            $rows .= '<tr style="height:'.$model['heights'][$position].'mm;">';

            foreach ($columns as $index => $column) {
                $rows .= '<td style="width:'.$model['widths'][$index].'mm;'.$cellStyle.$align($column).'">'.nl2br($e($model['rows'][$position][$index])).'</td>';
            }

            $rows .= '</tr>';
        }

        if ($page['carried_forward']) {
            $rows .= $this->carryRow($columns, $carryIndex, $context->labels->get('carried_forward'), $context->formatter->currency($through, $context->document->currency), $cellStyle, $align, $model['carry_height'], $e, $model['widths']);
        }

        $width = array_sum($model['widths']);

        return '<div class="el el-table" style="position:absolute;left:'.$this->mm((float) $element['x']).';top:'.$this->mm($top).';width:'.$this->mm((float) $width).';z-index:'.(int) ($element['z_index'] ?? 0)
            .';font-family:'.($style['font_family'] ?? 'Arial').', Helvetica, sans-serif;color:'.(is_string($style['color'] ?? null) && preg_match('/^#[0-9A-Fa-f]{3,8}$/', $style['color']) === 1 ? $style['color'] : '#000000').';">'
            .'<table style="width:'.$this->mm((float) $width).';border-collapse:collapse;table-layout:fixed;">'.$rows.'</table></div>';
    }

    /**
     * @param  list<array<string, mixed>>  $columns
     * @param  list<float>  $widths
     */
    private function carryRow(array $columns, ?int $carryIndex, string $label, string $total, string $cellStyle, \Closure $align, float $height, \Closure $e, array $widths): string
    {
        $row = '<tr style="height:'.$height.'mm;font-style:italic;">';
        $labelled = false;

        foreach ($columns as $index => $column) {
            $text = '';

            if ($index === $carryIndex) {
                $text = $total;
            } elseif (! $labelled) {
                $text = $label;
                $labelled = true;
            }

            $row .= '<td style="width:'.($widths[$index] ?? 20).'mm;'.$cellStyle.$align($column).'border-top:0.1mm solid #888;">'.$e($text).'</td>';
        }

        return $row.'</tr>';
    }

    /**
     * @param  array<string, mixed>  $element
     */
    private function region(array $element): string
    {
        $region = (string) ($element['region'] ?? (($element['type'] ?? '') === 'legal_footer' ? 'footer' : 'body'));

        return in_array($region, ['header', 'body', 'footer'], true) ? $region : 'body';
    }

    /**
     * @param  list<string>  $pages
     */
    private function document(array $pages, TemplateDraft $template, float $width, float $height): string
    {
        $css = $template->css === null ? '' : str_replace('</', '<\/', $template->css);

        return '<!DOCTYPE html><html><head><meta charset="utf-8"><style>@page{size:'.$this->mm($width).' '.$this->mm($height).';margin:0}'
            .'html,body{margin:0;padding:0;font-family:Arial,Helvetica,sans-serif;}.page{page-break-after:always;}.page:last-child{page-break-after:auto;}'.$css
            .'</style></head><body>'.implode('', $pages).'</body></html>';
    }

    private function mm(float $value): string
    {
        return rtrim(rtrim(number_format($value, 3, '.', ''), '0'), '.').'mm';
    }
}
