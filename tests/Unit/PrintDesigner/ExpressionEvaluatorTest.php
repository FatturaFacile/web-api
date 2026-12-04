<?php

declare(strict_types=1);

use Modules\PrintDesigner\Domain\Services\Expression\ExpressionEvaluator;
use Modules\PrintDesigner\Domain\Services\Expression\ExpressionParser;

test('arithmetic, comparison and boolean operators are evaluated', function (): void {
    $data = ['Document' => ['Currency' => 'EUR', 'Totals' => ['Net' => 150]]];
    $evaluator = new ExpressionEvaluator;

    expect($evaluator->evaluate("Document.Currency == 'EUR' and Document.Totals.Net > 100", $data))->toBeTrue()
        ->and($evaluator->evaluate('round(Document.Totals.Net * 0.1, 1)', $data))->toEqual(15.0)
        ->and($evaluator->evaluate('min(3, 2) + abs(0 - 4)', []))->toEqual(6.0)
        ->and($evaluator->evaluate("Document.Currency == 'CHF' or not Document.Totals.Net > 200", $data))->toBeTrue();
});

test('visibility defaults to true without an expression and follows the value otherwise', function (): void {
    $evaluator = new ExpressionEvaluator;

    expect($evaluator->isVisible(null, []))->toBeTrue()
        ->and($evaluator->isVisible('Document.SplitPayment', ['Document' => ['SplitPayment' => false]]))->toBeFalse()
        ->and($evaluator->isVisible('not Document.SplitPayment', ['Document' => ['SplitPayment' => false]]))->toBeTrue();
});

test('unknown functions and code injection attempts are rejected', function (string $expression): void {
    expect(fn () => (new ExpressionEvaluator)->evaluate($expression, ['Document' => ['Totals' => ['Net' => 1]]]))
        ->toThrow(InvalidArgumentException::class);
})->with([
    'system call' => 'system("ls")',
    'backticks' => '`ls`',
    'variable' => '$x',
    'statement separator' => 'Document.Totals.Net; 1',
    'dangling call' => 'a.b(',
    'eval' => 'eval("1")',
]);

test('a path outside the data evaluates to null and never reaches the runtime', function (): void {
    expect((new ExpressionEvaluator)->evaluate('Document.Foo.__construct', ['Document' => ['Totals' => ['Net' => 1]]]))->toBeNull();
});

test('over-long expressions are refused', function (): void {
    expect(fn () => (new ExpressionParser)->parse(str_repeat('1 + ', ExpressionParser::MAX_LENGTH).'1'))->toThrow(InvalidArgumentException::class);
});

test('the parser lists the paths an expression reads', function (): void {
    $parser = new ExpressionParser;

    expect($parser->paths($parser->parse("Document.Currency == 'EUR' and Document.Totals.Net > 1")))
        ->toEqualCanonicalizing(['Document.Currency', 'Document.Totals.Net']);
});
