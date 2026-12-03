<?php

declare(strict_types=1);

use App\Models\Product;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;

require_once __DIR__.'/IpSupport.php';

uses(RefreshDatabase::class);

/**
 * Sales of the first quarter of 2027 of the SKU VALVE-1 to German customers: 100 x 100 with a 10% line discount, 50 x 100, a credit note of 10 x 100, plus
 * sales that the statement must leave out (an Austrian customer and an invoice in Swiss francs).
 *
 * @return array{agreement: IpLicensingAgreement, product: Model}
 */
function ipRoyaltySetUp(object $test, array $agreement = []): array
{
    ipSetUp($test);
    $customer = ipContact($test->tenant, 'DE');
    $austrian = ipContact($test->tenant, 'AT');
    $product = ipProduct($test->tenant, 'VALVE-1');

    ipPostedSale($test->tenant, $customer, $product, '2027-01-20', 100, 100, 9000);
    ipPostedSale($test->tenant, $customer, $product, '2027-02-10', 50, 100, 5000);
    ipPostedSale($test->tenant, $customer, $product, '2027-03-05', 10, 100, 1000, 'credit_note');
    ipPostedSale($test->tenant, $austrian, $product, '2027-02-11', 500, 100, 50000);
    ipPostedSale($test->tenant, $customer, $product, '2027-02-12', 500, 100, 50000, 'standard', 'CHF');

    $licensee = ipContact($test->tenant, 'DE');
    $created = ipAgreement($test, (string) $licensee->id, $agreement + ['covered_product_skus' => ['VALVE-1']]);

    return ['agreement' => $created, 'product' => $product];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ipStatementPayload(string $agreementId, string $start = '2027-01-01', string $end = '2027-03-31', array $overrides = []): array
{
    return array_merge(['agreement_id' => $agreementId, 'period_start' => $start, 'period_end' => $end], $overrides);
}

test('an agreement is created as a draft with its advance balance and activated only with a tier grid', function (): void {
    ipSetUp($this);
    $counterparty = ipContact($this->tenant);

    $id = (string) $this->postJson(IP_API.'/agreements', ipAgreementPayload((string) $counterparty->id, ['upfront_advance_amount' => 300]))->assertCreated()
        ->assertJsonPath('data.status', 'DRAFT')->assertJsonPath('data.advance_recoupment_balance', 300)->assertJsonPath('data.deductible_items_config.freight', false)->json('data.id');

    $this->postJson(IP_API.'/agreements/'.$id.'/status', ['status' => 'ACTIVE'])->assertOk()->assertJsonPath('data.status', 'ACTIVE');
    $this->putJson(IP_API.'/agreements/'.$id, ipAgreementPayload((string) $counterparty->id))->assertUnprocessable()->assertJsonPath('code', 'agreement_locked');
    $this->postJson(IP_API.'/agreements/'.$id.'/status', ['status' => 'DRAFT'])->assertUnprocessable()->assertJsonPath('code', 'agreement_invalid_transition');
});

test('the tier grid must start at zero, be contiguous and end open', function (): void {
    ipSetUp($this);
    $counterparty = ipContact($this->tenant);
    $tiers = static fn (array $rows): array => ipAgreementPayload((string) $counterparty->id, ['royalty_basis' => 'TIERED_VOLUME_REVENUE', 'royalty_rate_tiers' => $rows]);

    $this->postJson(IP_API.'/agreements', $tiers([['min' => 0, 'max' => 100, 'rate_percent' => 5], ['min' => 150, 'max' => null, 'rate_percent' => 4]]))->assertUnprocessable()->assertJsonPath('code', 'invalid_tiers');
    $this->postJson(IP_API.'/agreements', $tiers([['min' => 10, 'max' => null, 'rate_percent' => 5]]))->assertUnprocessable()->assertJsonPath('code', 'invalid_tiers');
    $this->postJson(IP_API.'/agreements', $tiers([['min' => 0, 'max' => 100, 'rate_percent' => 5]]))->assertUnprocessable()->assertJsonPath('code', 'invalid_tiers');
    $this->postJson(IP_API.'/agreements', ipAgreementPayload((string) $counterparty->id, ['royalty_rate_tiers' => [['min' => 0, 'max' => null, 'rate_percent' => 5], ['min' => 1, 'max' => null, 'rate_percent' => 4]]]))
        ->assertUnprocessable()->assertJsonPath('code', 'invalid_tiers');
    $this->postJson(IP_API.'/agreements', $tiers([['min' => 0, 'max' => 100, 'rate_percent' => 5], ['min' => 100, 'max' => null, 'rate_percent' => 4]]))->assertCreated();
});

test('a custom withholding regime needs a rate and the guarantee period follows the amount', function (): void {
    ipSetUp($this);
    $counterparty = ipContact($this->tenant);

    $this->postJson(IP_API.'/agreements', ipAgreementPayload((string) $counterparty->id, ['withholding_tax_regime' => 'CUSTOM']))->assertUnprocessable()->assertJsonValidationErrors(['withholding_tax_rate']);
    $this->postJson(IP_API.'/agreements', ipAgreementPayload((string) $counterparty->id, ['minimum_guarantee_amount' => 5000]))->assertUnprocessable()->assertJsonValidationErrors(['minimum_guarantee_period']);
});

test('the simulator aggregates the ERP sales of the covered SKUs and territories and applies deductions, advance and withholding', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this, ['upfront_advance_amount' => 300]);

    $response = $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id))->assertOk()
        ->assertJsonPath('data.period.months', 3)
        ->assertJsonPath('data.source_data.erp.invoices', 3)
        ->assertJsonPath('data.source_data.erp.skipped_other_currency', 1)
        ->assertJsonPath('data.source_data.used.gross', 15000)
        ->assertJsonPath('data.source_data.used.discounts', 1000)
        ->assertJsonPath('data.source_data.used.returns', 1000)
        ->assertJsonPath('data.statement.deductions_amount', 2000)
        ->assertJsonPath('data.statement.net_royalty_base_amount', 13000)
        ->assertJsonPath('data.statement.calculated_royalty_amount', 650)
        ->assertJsonPath('data.statement.advance_recouped_amount', 300)
        ->assertJsonPath('data.statement.net_royalty_after_recoupment', 350)
        ->assertJsonPath('data.statement.withholding_tax_rate', 5)
        ->assertJsonPath('data.statement.withholding_tax_amount', 17.5)
        ->assertJsonPath('data.statement.net_settlement_amount', 332.5);

    expect($response->json('data.statement.tier_breakdown'))->toHaveCount(1);
    expect(IpRoyaltyStatement::query()->count())->toBe(0);
});

test('figures reported by the counterparty replace the ERP aggregation', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this);

    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id, overrides: ['gross_sales_amount' => 40000, 'returns' => 0, 'unconditional_discounts' => 0]))->assertOk()
        ->assertJsonPath('data.source_data.used.gross', 40000)
        ->assertJsonPath('data.statement.calculated_royalty_amount', 2000);
});

test('a draft is replaced when generated again and confirmed into a draft sales invoice that recoups the advance', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this, ['upfront_advance_amount' => 300]);

    $first = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->assertJsonPath('data.status', 'DRAFT')->json('data.id');
    $second = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->json('data.id');
    expect($second)->toBe($first)->and(IpRoyaltyStatement::query()->count())->toBe(1);

    $confirmed = $this->postJson(IP_API.'/statements/'.$first.'/confirm')->assertOk()
        ->assertJsonPath('data.status', 'INVOICED')->assertJsonPath('data.generated_invoice_type', 'sales')->assertJsonPath('data.advance_recouped_amount', 300);

    expect(IpLicensingAgreement::query()->findOrFail($agreement->id)->advance_recoupment_balance)->toBe('0.00')
        ->and(DB::table('invoices')->where('id', $confirmed->json('data.generated_invoice_id'))->value('status'))->toBe('draft')
        ->and(DB::table('invoice_items')->where('invoice_id', $confirmed->json('data.generated_invoice_id'))->where('unit_price', 350)->exists())->toBeTrue();

    $this->postJson(IP_API.'/statements/'.$first.'/confirm')->assertUnprocessable()->assertJsonPath('code', 'statement_not_draft');
    $this->deleteJson(IP_API.'/statements/'.$first)->assertUnprocessable()->assertJsonPath('code', 'statement_not_draft');
});

test('a confirmed statement blocks an overlapping period and the period must lie inside the agreement', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this);
    $id = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->json('data.id');
    $this->postJson(IP_API.'/statements/'.$id.'/confirm')->assertOk();

    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id, '2027-03-01', '2027-04-30'))->assertUnprocessable()->assertJsonPath('code', 'period_overlaps_statement');
    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id, '2026-10-01', '2026-12-31'))->assertUnprocessable()->assertJsonPath('code', 'period_outside_agreement');
    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id, '2027-03-31', '2027-03-01'))->assertUnprocessable()->assertJsonValidationErrors(['period_end']);
});

test('statements of a tiered agreement continue the tiers of the year across quarters', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this, [
        'royalty_basis' => 'TIERED_VOLUME_REVENUE',
        'royalty_rate_tiers' => [['min' => 0, 'max' => 10000, 'rate_percent' => 5], ['min' => 10000, 'max' => null, 'rate_percent' => 4]],
    ]);

    $first = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->assertJsonPath('data.calculated_royalty_amount', 620)->json('data.id');
    $this->postJson(IP_API.'/statements/'.$first.'/confirm')->assertOk();

    $customer = ipContact($this->tenant, 'DE');
    ipPostedSale($this->tenant, $customer, Product::query()->where('sku', 'VALVE-1')->firstOrFail(), '2027-05-10', 100, 100, 10000);

    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id, '2027-04-01', '2027-06-30'))->assertOk()
        ->assertJsonPath('data.statement.net_royalty_base_amount', 10000)
        ->assertJsonPath('data.statement.calculated_royalty_amount', 400);
});

test('an annual minimum guarantee bills the shortfall on the statement that closes the year', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this, ['minimum_guarantee_amount' => 2000, 'minimum_guarantee_period' => 'ANNUAL']);

    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id))->assertOk()
        ->assertJsonPath('data.statement.minimum_guarantee_target', 2000)->assertJsonPath('data.statement.minimum_guarantee_shortfall_amount', 0);

    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id, '2027-10-01', '2027-12-31'))->assertOk()
        ->assertJsonPath('data.statement.calculated_royalty_amount', 0)
        ->assertJsonPath('data.statement.minimum_guarantee_shortfall_amount', 2000)
        ->assertJsonPath('data.statement.total_payable_or_receivable_gross', 2000)
        ->assertJsonPath('data.statement.withholding_tax_amount', 100)
        ->assertJsonPath('data.statement.net_settlement_amount', 1900);
});

test('a statement of an incoming license confirms into a passive self invoice with the withholding', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this, ['direction' => 'LICENSING_IN', 'withholding_tax_regime' => 'EU_INTEREST_ROYALTIES_DIRECTIVE']);

    $id = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->json('data.id');
    $confirmed = $this->postJson(IP_API.'/statements/'.$id.'/confirm')->assertOk()->assertJsonPath('data.generated_invoice_type', 'passive')->assertJsonPath('data.withholding_tax_amount', 0);

    expect((float) DB::table('passive_invoices')->where('id', $confirmed->json('data.generated_invoice_id'))->value('total_amount'))->toBe(650.0);
});

test('a statement is disputed and settled through its lifecycle', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this);
    $id = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->json('data.id');

    $this->postJson(IP_API.'/statements/'.$id.'/settle')->assertUnprocessable()->assertJsonPath('code', 'statement_invalid_transition');
    $this->postJson(IP_API.'/statements/'.$id.'/confirm')->assertOk();
    $this->postJson(IP_API.'/statements/'.$id.'/dispute')->assertOk()->assertJsonPath('data.status', 'DISPUTED');
    $this->postJson(IP_API.'/statements/'.$id.'/settle')->assertOk()->assertJsonPath('data.status', 'SETTLED');
    $this->getJson(IP_API.'/statements?status=SETTLED')->assertOk()->assertJsonCount(1, 'data');
});

test('statements need an active agreement and an agreement with statements cannot be deleted', function (): void {
    ipSetUp($this);
    $counterparty = ipContact($this->tenant);
    $draft = ipAgreement($this, (string) $counterparty->id, [], false);

    $this->postJson(IP_API.'/statements', ipStatementPayload((string) $draft->id))->assertUnprocessable()->assertJsonPath('code', 'agreement_not_active');

    ['agreement' => $active] = ipRoyaltySetUp($this);
    $this->postJson(IP_API.'/statements', ipStatementPayload((string) $active->id))->assertCreated();
    $this->deleteJson(IP_API.'/agreements/'.$active->id)->assertUnprocessable()->assertJsonPath('code', 'agreement_has_statements');
});

test('another company cannot read the agreements or statements', function (): void {
    ['agreement' => $agreement] = ipRoyaltySetUp($this);
    $id = (string) $this->postJson(IP_API.'/statements', ipStatementPayload((string) $agreement->id))->assertCreated()->json('data.id');
    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(IP_API.'/agreements/'.$agreement->id)->assertNotFound();
    $this->getJson(IP_API.'/statements/'.$id)->assertNotFound();
    $this->postJson(IP_API.'/statements/preview', ipStatementPayload((string) $agreement->id))->assertUnprocessable()->assertJsonValidationErrors(['agreement_id']);
});
