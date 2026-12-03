<?php

declare(strict_types=1);

use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;
use Modules\PrintDesigner\Domain\Services\LayoutSchemaValidator;
use Modules\PrintDesigner\Domain\Services\SystemTemplateCatalog;
use Modules\PrintDesigner\Domain\Support\PageGeometry;
use Modules\PrintDesigner\Domain\Support\Violation;

/**
 * @param  array<string, mixed>  $layout
 * @return list<string>
 */
function layoutCodes(array $layout, ?string $css = null): array
{
    $page = PageGeometry::of(PageSize::A4, Orientation::PORTRAIT);

    return array_map(
        static fn (Violation $violation): string => $violation->code,
        (new LayoutSchemaValidator)->validate($layout, $page, BindingCatalog::paths(), $css),
    );
}

/**
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function textLayout(array $extra = []): array
{
    return ['schema_version' => 1, 'elements' => [
        ['id' => 'a', 'type' => 'text', 'x' => 10, 'y' => 10, 'width' => 50, 'height' => 10, 'content' => 'Hello {{Document.Number}}'] + $extra,
    ]];
}

test('every system template layout is valid', function (): void {
    foreach (SystemTemplateCatalog::all() as $template) {
        $page = PageGeometry::of($template['page_size'], $template['orientation'], $template['custom_width_mm'], $template['custom_height_mm']);

        expect((new LayoutSchemaValidator)->validate($template['layout'], $page, BindingCatalog::paths()))->toBe([], $template['key']);
    }
});

test('a layout without elements is rejected', function (): void {
    expect(layoutCodes([]))->toBe(['layout_elements_missing']);
});

test('a well formed text element passes', function (): void {
    expect(layoutCodes(textLayout()))->toBe([]);
});

test('duplicate and missing ids are rejected', function (): void {
    $layout = textLayout();
    $layout['elements'][] = $layout['elements'][0];
    $layout['elements'][] = ['type' => 'text', 'x' => 0, 'y' => 0, 'width' => 5, 'height' => 5];

    $codes = layoutCodes($layout);

    expect($codes)->toContain('element_id_duplicate')->and($codes)->toContain('element_id_invalid');
});

test('an element beyond the page edge is rejected', function (): void {
    expect(layoutCodes(textLayout(['x' => 200, 'width' => 50])))->toContain('element_geometry_invalid');
});

test('a binding outside the whitelist is rejected', function (): void {
    expect(layoutCodes(textLayout(['content' => '{{Server.Secret}}'])))->toContain('binding_not_allowed');
});

test('visibility expressions are validated against the whitelist and the grammar', function (): void {
    $validator = new LayoutSchemaValidator;

    expect($validator->checkExpression('Document.SplitPayment', BindingCatalog::paths()))->toBeNull()
        ->and($validator->checkExpression('system("ls")', BindingCatalog::paths())?->code)->toBe('expression_invalid')
        ->and($validator->checkExpression('Env.APP_KEY', BindingCatalog::paths())?->code)->toBe('expression_path_not_allowed');
});

test('custom css that can fetch or execute is rejected', function (string $css): void {
    expect(layoutCodes(textLayout(), $css))->toContain('css_not_allowed');
})->with([
    'remote import' => '@import url(http://evil.test/x.css);',
    'url' => '.a { background: url(http://evil.test/x.png); }',
    'expression' => '.a { width: expression(alert(1)); }',
    'script' => '</style><script>alert(1)</script>',
]);

test('an unavailable font is rejected', function (): void {
    expect(layoutCodes(textLayout(['style' => ['font_family' => 'Comic Papyrus']])))->toContain('font_not_available');
});
