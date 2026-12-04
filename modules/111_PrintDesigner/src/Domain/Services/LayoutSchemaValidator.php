<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services;

use InvalidArgumentException;
use Modules\PrintDesigner\Domain\Services\Expression\ExpressionParser;
use Modules\PrintDesigner\Domain\Support\BindingText;
use Modules\PrintDesigner\Domain\Support\LayoutWalker;
use Modules\PrintDesigner\Domain\Support\PageGeometry;
use Modules\PrintDesigner\Domain\Support\Violation;

/**
 * Structural validation of a layout schema: element types and ids, millimetre geometry inside the sheet, closed vocabularies, every `{{binding}}`
 * and every conditional expression checked against the whitelist of data paths (no code can reach the render engine), and a safe print stylesheet.
 */
final class LayoutSchemaValidator
{
    public const int MAX_ELEMENTS = 400;

    public const int MAX_DEPTH = 5;

    public const int MAX_CSS_LENGTH = 20000;

    /** Fonts a template may use (the Swiss payment part narrows them to the SIX list). */
    public const array FONTS = ['Liberation Sans', 'Arial', 'Helvetica', 'DejaVu Sans', 'Times New Roman', 'Courier New'];

    private const float TOLERANCE = 0.01;

    private const array REGIONS = ['header', 'body', 'footer'];

    private const array REPEATS = ['first', 'all', 'last'];

    private const array FLOWS = ['fixed', 'after_table'];

    private const array ALIGNMENTS = ['left', 'center', 'right', 'justify'];

    private const array SYMBOLOGIES = ['code128', 'ean13', 'qr'];

    public function __construct(private readonly ExpressionParser $parser = new ExpressionParser) {}

    /**
     * @param  array<string, mixed>  $layout
     * @param  list<string>  $allowedPaths  the standard paths plus the custom calculated fields of the tenant
     * @return list<Violation>
     */
    public function validate(array $layout, PageGeometry $page, array $allowedPaths, ?string $css = null): array
    {
        $violations = [];

        if (! isset($layout['elements']) || ! is_array($layout['elements'])) {
            return [Violation::error('layout_elements_missing')];
        }

        $allowed = array_flip($allowedPaths);
        $seen = [];
        $count = 0;
        $this->checkLevel(LayoutWalker::elements($layout), $page->width, $page->height, 1, $allowed, $seen, $count, $violations);

        if ($count > self::MAX_ELEMENTS) {
            $violations[] = Violation::error('too_many_elements', ['max' => self::MAX_ELEMENTS]);
        }

        if ($css !== null) {
            array_push($violations, ...$this->checkCss($css));
        }

        return $violations;
    }

    /**
     * Validates an expression against the whitelist; returns the violation or null.
     *
     * @param  list<string>  $allowedPaths
     */
    public function checkExpression(string $expression, array $allowedPaths, ?string $elementId = null): ?Violation
    {
        try {
            $paths = $this->parser->paths($this->parser->parse($expression));
        } catch (InvalidArgumentException $e) {
            return Violation::error('expression_invalid', ['expression' => $expression, 'reason' => $e->getMessage()], $elementId);
        }

        foreach ($paths as $path) {
            if (! in_array($path, $allowedPaths, true)) {
                return Violation::error('expression_path_not_allowed', ['expression' => $expression, 'path' => $path], $elementId);
            }
        }

        return null;
    }

    /**
     * @param  list<array<string, mixed>>  $elements
     * @param  array<string, int>  $allowed
     * @param  array<string, true>  $seen
     * @param  list<Violation>  $violations
     */
    private function checkLevel(array $elements, float $boundWidth, float $boundHeight, int $depth, array $allowed, array &$seen, int &$count, array &$violations): void
    {
        foreach ($elements as $element) {
            $count++;
            $id = isset($element['id']) && is_string($element['id']) ? $element['id'] : '';
            $type = (string) ($element['type'] ?? '');

            if ($id === '' || strlen($id) > 64) {
                $violations[] = Violation::error('element_id_invalid');
            } elseif (isset($seen[$id])) {
                $violations[] = Violation::error('element_id_duplicate', ['id' => $id], $id);
            }

            $seen[$id] = true;

            if (! in_array($type, LayoutWalker::TYPES, true)) {
                $violations[] = Violation::error('element_type_invalid', ['type' => $type], $id);

                continue;
            }

            $this->checkGeometry($element, $id, $boundWidth, $boundHeight, $depth, $violations);
            $this->checkVocabulary($element, $id, $violations);
            $this->checkStyle($element, $id, $violations);
            $this->checkBindings($element, $id, $allowed, $violations);

            if ($type === 'table') {
                $this->checkTable($element, $id, $allowed, $violations);
            }

            if (is_array($element['children'] ?? null) && $element['children'] !== []) {
                if ($type !== 'container') {
                    $violations[] = Violation::error('children_only_in_container', [], $id);
                } elseif ($depth >= self::MAX_DEPTH) {
                    $violations[] = Violation::error('container_too_deep', ['max' => self::MAX_DEPTH], $id);
                } else {
                    $this->checkLevel(
                        array_values(array_filter($element['children'], 'is_array')),
                        (float) ($element['width'] ?? 0), (float) ($element['height'] ?? 0), $depth + 1, $allowed, $seen, $count, $violations,
                    );
                }
            }
        }
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  list<Violation>  $violations
     */
    private function checkGeometry(array $element, string $id, float $boundWidth, float $boundHeight, int $depth, array &$violations): void
    {
        foreach (['x', 'y', 'width', 'height'] as $key) {
            if (! isset($element[$key]) || ! is_numeric($element[$key]) || (float) $element[$key] < 0) {
                $violations[] = Violation::error('element_geometry_invalid', ['field' => $key], $id);

                return;
            }
        }

        [$x, $y, $width, $height] = [(float) $element['x'], (float) $element['y'], (float) $element['width'], (float) $element['height']];

        if ($width + $height <= 0.0) {
            $violations[] = Violation::error('element_geometry_invalid', ['field' => 'size'], $id);

            return;
        }

        $outside = $x + $width > $boundWidth + self::TOLERANCE || $y + $height > $boundHeight + self::TOLERANCE;

        if ($outside) {
            $violations[] = Violation::error($depth > 1 ? 'element_outside_container' : 'element_outside_page', ['id' => $id], $id)->at($x, $y, $width, $height, $boundHeight);
        }
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  list<Violation>  $violations
     */
    private function checkVocabulary(array $element, string $id, array &$violations): void
    {
        foreach ([['region', self::REGIONS], ['repeat', self::REPEATS], ['flow', self::FLOWS]] as [$key, $values]) {
            if (isset($element[$key]) && ! in_array($element[$key], $values, true)) {
                $violations[] = Violation::error('element_property_invalid', ['property' => $key], $id);
            }
        }

        $symbology = $element['barcode']['symbology'] ?? null;

        if (($element['type'] ?? null) === 'barcode' && $symbology !== null && ! in_array($symbology, self::SYMBOLOGIES, true)) {
            $violations[] = Violation::error('barcode_symbology_invalid', ['symbology' => is_scalar($symbology) ? (string) $symbology : ''], $id);
        }
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  list<Violation>  $violations
     */
    private function checkStyle(array $element, string $id, array &$violations): void
    {
        $style = $element['style'] ?? [];

        if (! is_array($style)) {
            $violations[] = Violation::error('element_property_invalid', ['property' => 'style'], $id);

            return;
        }

        if (isset($style['font_family']) && ! in_array($style['font_family'], self::FONTS, true)) {
            $violations[] = Violation::error('font_not_available', ['font' => (string) $style['font_family']], $id);
        }

        if (isset($style['font_size_pt']) && (! is_numeric($style['font_size_pt']) || $style['font_size_pt'] < 4 || $style['font_size_pt'] > 96)) {
            $violations[] = Violation::error('font_size_invalid', ['size' => is_scalar($style['font_size_pt']) ? (string) $style['font_size_pt'] : ''], $id);
        }

        if (isset($style['text_align']) && ! in_array($style['text_align'], self::ALIGNMENTS, true)) {
            $violations[] = Violation::error('element_property_invalid', ['property' => 'text_align'], $id);
        }

        foreach (['color', 'background', 'border_color'] as $key) {
            if (isset($style[$key]) && (! is_string($style[$key]) || preg_match('/^#[0-9A-Fa-f]{3,8}$/', $style[$key]) !== 1)) {
                $violations[] = Violation::error('color_invalid', ['property' => $key], $id);
            }
        }
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, int>  $allowed
     * @param  list<Violation>  $violations
     */
    private function checkBindings(array $element, string $id, array $allowed, array &$violations): void
    {
        $paths = [];

        foreach ([(string) ($element['content'] ?? ''), (string) ($element['barcode']['value'] ?? '')] as $text) {
            array_push($paths, ...BindingText::bindings($text));
        }

        if (isset($element['binding']) && is_string($element['binding']) && $element['binding'] !== '') {
            $paths[] = BindingText::strip($element['binding']);
        }

        foreach ($paths as $path) {
            if (! isset($allowed[$path])) {
                $violations[] = Violation::error('binding_not_allowed', ['path' => $path], $id);
            }
        }

        $condition = $element['visible_if'] ?? null;

        if (is_string($condition) && trim($condition) !== '') {
            $violation = $this->checkExpression($condition, array_keys($allowed), $id);

            if ($violation !== null) {
                $violations[] = $violation;
            }
        }
    }

    /**
     * @param  array<string, mixed>  $element
     * @param  array<string, int>  $allowed
     * @param  list<Violation>  $violations
     */
    private function checkTable(array $element, string $id, array $allowed, array &$violations): void
    {
        $columns = $element['table']['columns'] ?? null;

        if (! is_array($columns) || $columns === []) {
            $violations[] = Violation::error('table_columns_missing', [], $id);

            return;
        }

        $total = 0.0;

        foreach ($columns as $column) {
            $key = is_array($column) && is_string($column['key'] ?? null) ? BindingText::strip($column['key']) : '';

            if ($key === '' || ! isset($allowed[$key])) {
                $violations[] = Violation::error('binding_not_allowed', ['path' => $key], $id);
            }

            $total += is_array($column) && is_numeric($column['width'] ?? null) ? (float) $column['width'] : 0.0;
        }

        if ($total > (float) ($element['width'] ?? 0) + 0.5) {
            $violations[] = Violation::error('table_columns_too_wide', ['columns' => round($total, 2), 'width' => (float) ($element['width'] ?? 0)], $id);
        }
    }

    /**
     * @return list<Violation>
     */
    private function checkCss(string $css): array
    {
        if (strlen($css) > self::MAX_CSS_LENGTH) {
            return [Violation::error('css_too_long', ['max' => self::MAX_CSS_LENGTH])];
        }

        if (preg_match('/@import|expression\s*\(|javascript:|behavior\s*:|-moz-binding|<\s*\/?\s*(script|style|iframe|link)|url\s*\(\s*[\'"]?\s*(https?:|\/\/|file:|data:text)/i', $css) === 1) {
            return [Violation::error('css_not_allowed')];
        }

        return [];
    }
}
