<?php

declare(strict_types=1);

use Modules\CustomFields\Domain\Formula\FormulaEvaluator;
use Modules\CustomFields\Domain\Formula\FormulaException;

function cfFormula(string $expression, array $context = []): int|float|string|bool|null
{
    return (new FormulaEvaluator)->evaluate($expression, $context);
}

test('arithmetic follows the usual precedence and parentheses', function (): void {
    expect(cfFormula('1 + 2 * 3'))->toBe(7)
        ->and(cfFormula('(1 + 2) * 3'))->toBe(9)
        ->and(cfFormula('10 / 4'))->toBe(2.5)
        ->and(cfFormula('10 % 4'))->toBe(2)
        ->and(cfFormula('-3 + 5'))->toBe(2)
        ->and(cfFormula('2 * -3'))->toBe(-6);
});

test('variables are read from the context, dotted paths included, and a missing one counts as zero', function (): void {
    $context = ['total_net' => 200, 'custom' => ['discount' => 10]];

    expect(cfFormula('total_net - custom.discount', $context))->toBe(190)
        ->and(cfFormula('total_net + missing', $context))->toBe(200)
        ->and(cfFormula('custom.discount * 2', $context))->toBe(20);
});

test('division by zero gives no value instead of failing', function (): void {
    expect(cfFormula('5 / 0'))->toBeNull()
        ->and(cfFormula('5 % 0'))->toBeNull();
});

test('comparison and boolean operators return booleans', function (): void {
    expect(cfFormula('3 > 2 and 2 >= 2'))->toBeTrue()
        ->and(cfFormula('3 < 2 or 1 == 2'))->toBeFalse()
        ->and(cfFormula('!(1 == 2)'))->toBeTrue()
        ->and(cfFormula('"a" != "b"'))->toBeTrue();
});

test('the whitelisted functions work', function (): void {
    expect(cfFormula('round(2.456, 2)'))->toBe(2.46)
        ->and(cfFormula('ceil(2.1)'))->toBe(3)
        ->and(cfFormula('floor(2.9)'))->toBe(2)
        ->and(cfFormula('abs(-4)'))->toBe(4)
        ->and(cfFormula('min(4, 2, 9)'))->toBe(2)
        ->and(cfFormula('max(4, 2, 9)'))->toBe(9)
        ->and(cfFormula('sum(1, 2, 3)'))->toBe(6)
        ->and(cfFormula('if(1 > 2, "yes", "no")'))->toBe('no')
        ->and(cfFormula('coalesce(missing, 0, 5)'))->toBe(0)
        ->and(cfFormula('concat("A", "-", 7)'))->toBe('A-7')
        ->and(cfFormula('upper("abc")'))->toBe('ABC')
        ->and(cfFormula('lower("ABC")'))->toBe('abc')
        ->and(cfFormula('len("abcd")'))->toBe(4)
        ->and(cfFormula('days_between("2027-01-01", "2027-01-31")'))->toBe(30);
});

test('a formula can use a field value inside a function', function (): void {
    expect(cfFormula('round(total_net * (1 + vat_rate / 100), 2)', ['total_net' => 100, 'vat_rate' => 8.1]))->toBe(108.1);
});

test('variables lists the fields the expression reads once each', function (): void {
    $variables = (new FormulaEvaluator)->variables('total_net + custom.a * custom.a - if(x > 1, y, 0)');

    expect($variables)->toEqualCanonicalizing(['total_net', 'custom.a', 'x', 'y']);
});

test('syntax errors are reported with a code', function (string $expression, string $code): void {
    try {
        cfFormula($expression);
        $this->fail('The formula should have been refused.');
    } catch (FormulaException $exception) {
        expect($exception->getMessage())->toBe($code);
    }
})->with([
    'empty' => ['  ', 'empty'],
    'unterminated string' => ['"abc', 'unterminated_string'],
    'unknown function' => ['system("ls")', 'unknown_function'],
    'unexpected character' => ['1 # 2', 'unexpected_character'],
    'missing parenthesis' => ['round(1, 2', 'missing_parenthesis'],
    'unexpected end' => ['1 +', 'unexpected_end'],
]);

test('a formula that is too long or too deep is refused', function (): void {
    expect(fn () => cfFormula(str_repeat('1+', 600).'1'))->toThrow(FormulaException::class)
        ->and(fn () => cfFormula(str_repeat('(', 80).'1'.str_repeat(')', 80)))->toThrow(FormulaException::class);
});

test('code can not be executed through a formula', function (): void {
    foreach (['phpinfo()', 'system("id")', 'exec("id")', '`id`', '$a', 'eval("1")', 'file_get_contents("/etc/passwd")'] as $expression) {
        expect(fn () => cfFormula($expression))->toThrow(FormulaException::class);
    }
});

test('assertValid accepts a good formula and refuses a bad one', function (): void {
    $evaluator = new FormulaEvaluator;
    $evaluator->assertValid('a + b');

    expect(fn () => $evaluator->assertValid('a +'))->toThrow(FormulaException::class);
});
