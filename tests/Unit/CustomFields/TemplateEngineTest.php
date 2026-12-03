<?php

declare(strict_types=1);

use Modules\CustomFields\Application\Print\HtmlSanitizer;
use Modules\CustomFields\Application\Print\TemplateEngine;

function cfRender(string $template, array $data = []): string
{
    return (new TemplateEngine)->render($template, $data);
}

test('variables are looked up by dotted path and escaped', function (): void {
    $data = ['customer' => ['name' => 'Rossi & Figli <srl>'], 'document' => ['number' => 'FT-1']];

    expect(cfRender('{{ document.number }} - {{ customer.name }}', $data))->toBe('FT-1 - Rossi &amp; Figli &lt;srl&gt;')
        ->and(cfRender('[{{ unknown.path }}]', $data))->toBe('[]');
});

test('the filters format money, numbers, dates and case by the language of the document', function (): void {
    $data = ['_language' => 'it', 'document' => ['currency' => 'EUR'], 'total' => 1234.5, 'qty' => 3, 'date' => '2027-03-09', 'name' => 'Acme'];

    expect(cfRender('{{ total | money }}', $data))->toBe('1.234,50 EUR')
        ->and(cfRender('{{ total | money }}', [...$data, '_language' => 'en']))->toBe('1,234.50 EUR')
        ->and(cfRender('{{ qty | number }}', $data))->toBe('3')
        ->and(cfRender('{{ date | date }}', $data))->toBe('09.03.2027')
        ->and(cfRender('{{ date | date }}', [...$data, '_language' => 'en']))->toBe('2027-03-09')
        ->and(cfRender('{{ name | upper }}/{{ name | lower }}', $data))->toBe('ACME/acme');
});

test('loops repeat their body for each item with an alias and the position', function (): void {
    $data = ['lines' => [['description' => 'A'], ['description' => 'B'], ['description' => 'C']]];

    expect(cfRender('{{#each lines as line}}{{ index }}={{ line.description }};{{/each}}', $data))->toBe('1=A;2=B;3=C;')
        ->and(cfRender('{{#each missing as x}}never{{/each}}', $data))->toBe('');
});

test('conditions show one branch and unless inverts them', function (): void {
    $template = '{{#if flag}}yes{{else}}no{{/if}}|{{#unless flag}}hidden{{/unless}}';

    expect(cfRender($template, ['flag' => true]))->toBe('yes|')
        ->and(cfRender($template, ['flag' => false]))->toBe('no|hidden')
        ->and(cfRender($template, ['flag' => '0.00']))->toBe('no|hidden')
        ->and(cfRender('{{#if rows}}has{{else}}none{{/if}}', ['rows' => []]))->toBe('none');
});

test('loops and conditions nest', function (): void {
    $data = ['lines' => [['d' => 'A', 'discount' => 5], ['d' => 'B', 'discount' => 0]]];

    expect(cfRender('{{#each lines as l}}{{ l.d }}{{#if l.discount}}*{{/if}} {{/each}}', $data))->toBe('A* B ');
});

test('a template can not run code or read private members', function (): void {
    $object = new class
    {
        public string $name = 'visible';

        public string $_secret = 'hidden';
    };
    $output = cfRender('{{ phpinfo() }}{{ obj.name }}|{{ obj._secret }}', ['obj' => $object]);

    expect($output)->toBe('visible|');
});

test('the number of iterations is capped', function (): void {
    $items = array_fill(0, 5000, ['v' => 'x']);

    expect(strlen(cfRender('{{#each items as i}}.{{/each}}', ['items' => $items])))->toBe(2000);
});

test('the sanitizer removes scripts, event handlers and dangerous urls but keeps the formatting', function (): void {
    $clean = (new HtmlSanitizer)->html(
        '<p onclick="x()" style="color:red">Hello <b>world</b></p><script>alert(1)</script>'
        .'<a href="javascript:alert(1)">bad</a><a href="https://example.com">good</a>'
        .'<img src="http://tracker.example/x.png"><img src="data:image/png;base64,AAAA"><iframe src="https://x.test"></iframe>',
    );

    expect($clean)->toContain('<b>world</b>')
        ->toContain('color:red')
        ->toContain('href="https://example.com"')
        ->toContain('data:image/png;base64,AAAA')
        ->not->toContain('<script')
        ->not->toContain('onclick')
        ->not->toContain('javascript:')
        ->not->toContain('tracker.example')
        ->not->toContain('<iframe');
});

test('the css sanitizer removes imports, expressions and script urls', function (): void {
    $css = (new HtmlSanitizer)->css("@import url('https://evil.test/x.css'); .a { color: red; width: expression(alert(1)); background: url(javascript:alert(1)); }");

    expect($css)->toContain('color: red')
        ->not->toContain('@import')
        ->not->toContain('expression(')
        ->not->toContain('javascript:');
});
