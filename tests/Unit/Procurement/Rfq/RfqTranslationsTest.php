<?php

declare(strict_types=1);

use App\Domain\Procurement\Rfq\ValueObjects\EvaluationWeights;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;

/**
 * @return list<string> dotted translation keys of an array, depth first
 */
function rfqLangKeys(array $messages, string $prefix = ''): array
{
    $keys = [];
    foreach ($messages as $key => $value) {
        $path = $prefix === '' ? (string) $key : "{$prefix}.{$key}";
        array_push($keys, ...(is_array($value) ? rfqLangKeys($value, $path) : [$path]));
    }

    return $keys;
}

test('rfq translations have the same keys in it, de, fr and en', function (): void {
    $reference = rfqLangKeys(require base_path('lang/en/rfq.php'));
    sort($reference);

    foreach (['it', 'de', 'fr'] as $locale) {
        $keys = rfqLangKeys(require base_path("lang/{$locale}/rfq.php"));
        sort($keys);

        expect($keys)->toBe($reference);
    }
});

test('every rfq.errors key used by the RFQ layers exists and no literal English violation message is left', function (): void {
    $errors = (require base_path('lang/en/rfq.php'))['errors'];
    $files = [];
    foreach (['app/Application/Procurement/Rfq', 'app/Domain/Procurement/Rfq', 'app/Infrastructure/Procurement/Rfq'] as $dir) {
        foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path($dir))) as $file) {
            if ($file->isFile() && $file->getExtension() === 'php') {
                $files[] = $file->getPathname();
            }
        }
    }

    expect($files)->not->toBeEmpty();

    foreach ($files as $path) {
        $source = (string) file_get_contents($path);

        expect(preg_match('/new ProcurementRuleViolation\(\s*["\']/', $source))->toBe(0, "Literal message in {$path}");

        preg_match_all("/__\\('rfq\\.errors\\.([a-z_]+)'/", $source, $matches);
        foreach ($matches[1] as $key) {
            expect($errors)->toHaveKey($key);
        }
    }
});

test('rule violations carry the message of the active locale with its parameters', function (): void {
    app()->setLocale('it');

    try {
        new EvaluationWeights(60, 30, 20);
        $this->fail('Weights summing to 110 must be rejected.');
    } catch (ProcurementRuleViolation $violation) {
        expect($violation->field)->toBe('evaluation_weights')
            ->and($violation->getMessage())->toBe(__('rfq.evaluation_weights.sum', [], 'it'))
            ->and($violation->getMessage())->not->toBe(__('rfq.evaluation_weights.sum', [], 'en'));
    }

    expect(__('rfq.errors.status_not_awardable', ['status' => 'cancelled'], 'de'))->toContain('cancelled')
        ->and(__('rfq.errors.status_not_awardable', ['status' => 'cancelled'], 'fr'))->toContain('cancelled');
});
