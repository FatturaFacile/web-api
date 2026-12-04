<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DynamicMultiCurrencyPricing\Application\Services\QuoteFxClauseResolver;
use Modules\Invoicing\Models\SalesQuote;

require_once __DIR__.'/FxPricingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fxpSetUp($this);
    fxpSeedClauseTexts();
    $this->list = fxpList($this);
    $this->resolver = app(QuoteFxClauseResolver::class);
});

it('resolves the clause of a price list with its rate, source and threshold in the four PDF languages', function (): void {
    $english = $this->resolver->previewFor($this->list, 'en');

    expect($english['title'])->toBe('Exchange rate adjustment clause')
        ->and($english['rate_line'])->toBe('1 EUR = 0.9500 CHF')
        ->and($english['threshold'])->not->toBe('')
        ->and($english['body'])->not->toContain(':rate')->not->toContain(':threshold');

    expect($this->resolver->previewFor($this->list, 'de')['title'])->toBe('Wechselkursanpassungsklausel')
        ->and($this->resolver->previewFor($this->list, 'fr')['source'])->toBe('BNS')
        ->and($this->resolver->previewFor($this->list, 'it')['body'])->toContain('tasso di cambio di riferimento');
});

it('resolves the clause of a quote through its published price list, and nothing once the clause is switched off', function (): void {
    $quote = new SalesQuote(['currency' => 'CHF', 'price_list_id' => (string) $this->list->published_price_list_id]);
    $quote->setRelation('tenant', $this->tenant);
    $this->list->update(['base_currency' => 'EUR', 'target_currency' => 'CHF']);

    $clause = $this->resolver->forDocument($quote);
    expect($clause)->not->toBeNull()->and($clause['rate_line'])->toBe('1 EUR = 0.9500 CHF');

    $this->list->update(['fx_clause_enabled' => false]);
    expect($this->resolver->forDocument($quote))->toBeNull();
});

it('renders the clause partial with the rate line, the source and the body', function (): void {
    $clause = $this->resolver->previewFor($this->list, 'en');
    $html = view('documents.partials.fx-clause', ['clause' => $clause])->render();

    expect($html)->toContain('data-test="fx-clause"')->toContain($clause['title'])->toContain('1 EUR = 0.9500 CHF');
});
