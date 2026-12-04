<?php

declare(strict_types=1);

use Modules\Platform\Localization\Customizer\Domain\Services\IcuPlaceholderValidator;

beforeEach(function (): void {
    $this->validator = new IcuPlaceholderValidator;
});

it('accepts a reworded text that keeps every placeholder', function (string $source, string $candidate): void {
    expect($this->validator->validate($source, $candidate)->isValid())->toBeTrue();
})->with([
    'mustache' => ['Invoice for {{customerName}}', 'Fee note for {{customerName}}'],
    'single braces' => ['Hello {name}, you have {count} items', '{count} items for {name}'],
    'positional' => ['Row {0} of {1}', 'Line {0} out of {1}'],
    'spaces inside the braces' => ['Hello { name }', 'Dear {name}'],
    'no placeholder' => ['Save', 'Store'],
    'both styles' => ['{{customer}} owes {amount}', 'Amount {amount} due from {{customer}}'],
]);

it('rejects a missing placeholder and names it', function (): void {
    $result = $this->validator->validate('Invoice for {{customerName}} of {amount}', 'Invoice for {{customerName}}');

    expect($result->isValid())->toBeFalse()
        ->and($result->codes())->toBe(['missing_placeholder'])
        ->and($result->errors()[0]['placeholder'])->toBe('{amount}');
});

it('rejects a renamed placeholder as one missing and one unknown', function (): void {
    $result = $this->validator->validate('Hello {name}', 'Hello {firstName}');

    expect($result->isValid())->toBeFalse()
        ->and($result->codes())->toEqualCanonicalizing(['missing_placeholder', 'unknown_placeholder']);
});

it('rejects an extra placeholder the system text does not have', function (): void {
    $result = $this->validator->validate('Save', 'Save {user}');

    expect($result->codes())->toBe(['unknown_placeholder']);
});

it('treats the mustache and the single-brace style of a name as different placeholders', function (): void {
    $result = $this->validator->validate('Hello {{name}}', 'Hello {name}');

    expect($result->isValid())->toBeFalse()
        ->and($result->codes())->toEqualCanonicalizing(['missing_placeholder', 'unknown_placeholder']);
});

it('rejects unbalanced braces', function (string $candidate): void {
    expect($this->validator->validate('Hello {name}', $candidate)->codes())->toContain('unbalanced_braces');
})->with([
    'open' => ['Hello {name'],
    'close' => ['Hello name}'],
    'extra open' => ['Hello {{name}'],
    'stray close after a placeholder' => ['Hello {name}}'],
]);

it('rejects a malformed placeholder', function (string $candidate): void {
    expect($this->validator->validate('Hello {name}', $candidate)->codes())->toContain('malformed_placeholder');
})->with([
    'empty' => ['Hello {}'],
    'space in the name' => ['Hello {first name}'],
    'unknown icu type' => ['Hello {name, banana, x {y}}'],
]);

it('accepts a plural block with the same branches, in another wording', function (): void {
    $source = '{count, plural, one {# document} other {# documents}}';

    expect($this->validator->validate($source, '{count, plural, one {# file} other {# files}}')->isValid())->toBeTrue()
        ->and($this->validator->validate($source, '{count, plural, =0 {no files} one {# file} other {# files}}')->isValid())->toBeTrue();
});

it('requires the other branch and the same type for an ICU block', function (): void {
    $source = '{count, plural, one {# document} other {# documents}}';

    expect($this->validator->validate($source, '{count, plural, one {# file}}')->codes())->toBe(['icu_missing_other'])
        ->and($this->validator->validate($source, '{count, select, one {# file} other {# files}}')->codes())->toBe(['icu_type_mismatch'])
        ->and($this->validator->validate($source, 'Files: {count}')->codes())->toBe(['icu_type_mismatch'])
        ->and($this->validator->validate($source, 'No count here')->codes())->toBe(['missing_placeholder']);
});

it('collects the placeholders nested inside the branches of a select', function (): void {
    $source = '{gender, select, male {Mr {name}} female {Ms {name}} other {{name}}}';

    expect($this->validator->validate($source, '{gender, select, male {Sir {name}} female {Madam {name}} other {{name}}}')->isValid())->toBeTrue();

    $missingNested = $this->validator->validate($source, '{gender, select, male {Sir} female {Madam} other {Dear}}');

    expect($missingNested->isValid())->toBeFalse()
        ->and($missingNested->codes())->toBe(['missing_placeholder']);
});

it('does not count the variable of a plural twice when it is written inside its branches', function (): void {
    $placeholders = $this->validator->placeholders('{count, plural, one {{count} item} other {{count} items}}');

    expect($placeholders)->toHaveCount(1)
        ->and($placeholders[0]['name'])->toBe('count')
        ->and($placeholders[0]['style'])->toBe('icu')
        ->and($placeholders[0]['type'])->toBe('plural');
});

it('rejects a malformed plural block', function (): void {
    expect($this->validator->validate('{count, plural, one {# item} other {# items}}', '{count, plural, one {# item} other {# items}')->codes())->toContain('unbalanced_braces')
        ->and($this->validator->validate('{count, plural, one {# item} other {# items}}', '{count, plural, one # item}')->codes())->toContain('malformed_placeholder');
});

it('lists the placeholders of a text for the editor chips', function (): void {
    $tokens = array_column($this->validator->placeholders('Hello {{customerName}}, row {0} of {total}'), 'token');

    expect($tokens)->toBe(['{{customerName}}', '{0}', '{total}']);
});
