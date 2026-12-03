<?php

declare(strict_types=1);

use Modules\UniversalBankStatementImporter\Application\Services\RegexTesterService;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Presets\PresetCatalog;
use Modules\UniversalBankStatementImporter\Domain\Rules\RegexRuleEngine;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleDefinition;
use Modules\UniversalBankStatementImporter\Domain\Rules\RuleSubject;

/**
 * @param  array<string, mixed>  $overrides
 */
function bsiRule(array $overrides = []): RuleDefinition
{
    return RuleDefinition::fromArray(array_merge(['name' => 'rule', 'priority' => 100, 'match_field' => 'description', 'pattern' => 'x', 'action_type' => 'extract_invoice_ref'], $overrides));
}

function bsiSubject(string $description, string $amount = '-10.00', array $extra = []): RuleSubject
{
    return RuleSubject::fromArray(array_merge(['description' => $description, 'amount' => $amount, 'currency' => 'EUR'], $extra));
}

test('a bank fee at the start of the narrative is routed straight to the bank charges without an open item', function (): void {
    $rule = RuleDefinition::fromArray(['id' => 'r1'] + PresetCatalog::rules()['bank_fees']);
    $engine = new RegexRuleEngine;

    $fee = $engine->evaluate([$rule], bsiSubject('COMMISSIONI TRIMESTRALI', '-12.00'));
    $gebuehr = $engine->evaluate([$rule], bsiSubject('Gebühren Kontoführung', '-5.00'));
    $notAFee = $engine->evaluate([$rule], bsiSubject('Pagamento spese condominiali 2026', '-250.00'));
    $credit = $engine->evaluate([$rule], bsiSubject('COMMISSIONI storno', '12.00'));

    expect($fee->postingMode)->toBe(PostingMode::DIRECT_GL)
        ->and($fee->targetGlAccountId)->toBeNull()
        ->and($fee->classification)->toBe('bank_fee')
        ->and($fee->matchedRuleId)->toBe('r1')
        ->and($gebuehr->postingMode)->toBe(PostingMode::DIRECT_GL)
        ->and($notAFee->postingMode)->toBe(PostingMode::RECONCILIATION_QUEUE)
        ->and($notAFee->matched())->toBeFalse()
        ->and($credit->postingMode)->toBe(PostingMode::RECONCILIATION_QUEUE);
});

test('the invoice number and the customer code are extracted from the narrative with the capture group', function (): void {
    $rules = [RuleDefinition::fromArray(PresetCatalog::rules()['invoice_reference']), RuleDefinition::fromArray(PresetCatalog::rules()['customer_code'])];

    $outcome = (new RegexRuleEngine)->evaluate($rules, bsiSubject('Bonifico saldo FATT. N. 2026/145 cliente CLI-A104 grazie', '500.00'));

    expect($outcome->extractedInvoiceRef)->toBe('2026/145')
        ->and($outcome->extractedCustomerCode)->toBe('A104')
        ->and($outcome->postingMode)->toBe(PostingMode::RECONCILIATION_QUEUE)
        ->and($outcome->matches)->toHaveCount(2);
});

test('the QR reference and the creditor reference are found without any rule and a rule can override them', function (): void {
    $engine = new RegexRuleEngine;
    $subject = bsiSubject('Zahlung 21 00000 00003 13947 14300 09017', '100.00');

    expect($engine->evaluate([], $subject)->extractedQrScorRef)->toBe('210000000003139471430009017')
        ->and($engine->evaluate([], bsiSubject('SCOR RF18 5390 0754 7034', '100.00'))->extractedQrScorRef)->toBe('RF18539007547034');

    $override = bsiRule(['pattern' => 'REF[: ]*([A-Z0-9-]+)', 'action_type' => 'extract_qr_scor_ref', 'extraction_group' => '1']);
    expect($engine->evaluate([$override], bsiSubject('pay REF: ab-12 34', '100.00'))->extractedQrScorRef)->toBe('AB-12');
});

test('rules run in ascending priority, the first posting decision wins and stop on match ends the run', function (): void {
    $engine = new RegexRuleEngine;
    $ignore = bsiRule(['id' => 'ign', 'priority' => 10, 'pattern' => 'ACME', 'action_type' => 'ignore_line']);
    $direct = bsiRule(['id' => 'dir', 'priority' => 20, 'pattern' => 'ACME', 'action_type' => 'direct_gl_posting', 'target_gl_account_id' => 'gl-1']);
    $extract = bsiRule(['id' => 'ext', 'priority' => 30, 'pattern' => 'ACME (\d+)', 'action_type' => 'extract_customer_code', 'extraction_group' => '1']);

    $outcome = $engine->evaluate([$extract, $direct, $ignore], bsiSubject('ACME 77'));
    expect($outcome->postingMode)->toBe(PostingMode::IGNORED)->and($outcome->targetGlAccountId)->toBeNull()->and($outcome->extractedCustomerCode)->toBe('77')->and($outcome->matchedRuleId)->toBe('ign');

    $stopping = bsiRule(['id' => 'stop', 'priority' => 5, 'pattern' => 'ACME', 'action_type' => 'direct_gl_posting', 'target_gl_account_id' => 'gl-9', 'stop_on_match' => true]);
    $stopped = $engine->evaluate([$extract, $ignore, $stopping], bsiSubject('ACME 77'));
    expect($stopped->postingMode)->toBe(PostingMode::DIRECT_GL)->and($stopped->targetGlAccountId)->toBe('gl-9')->and($stopped->extractedCustomerCode)->toBeNull();
});

test('a direct posting rule without an account does nothing, an FX difference rule posts to its account', function (): void {
    $engine = new RegexRuleEngine;

    $noAccount = bsiRule(['pattern' => 'ACME', 'action_type' => 'direct_gl_posting']);
    $fx = bsiRule(['pattern' => 'KURSDIFFERENZ', 'action_type' => 'fx_difference', 'target_gl_account_id' => 'gl-fx']);

    expect($engine->evaluate([$noAccount], bsiSubject('ACME'))->postingMode)->toBe(PostingMode::RECONCILIATION_QUEUE);

    $outcome = $engine->evaluate([$fx], bsiSubject('Kursdifferenz Fremdwährung', '0.35'));
    expect($outcome->postingMode)->toBe(PostingMode::DIRECT_GL)->and($outcome->targetGlAccountId)->toBe('gl-fx')->and($outcome->classification)->toBe('fx_difference');
});

test('the conditions restrict a rule by direction, absolute amount and currency', function (): void {
    $engine = new RegexRuleEngine;
    $rule = bsiRule(['pattern' => 'ACME', 'action_type' => 'extract_customer_code', 'extraction_group' => '0', 'conditions' => ['direction' => 'credit', 'min_amount' => '100', 'max_amount' => '1000', 'currency' => 'EUR']]);

    expect($engine->evaluate([$rule], bsiSubject('ACME', '500.00'))->extractedCustomerCode)->toBe('ACME')
        ->and($engine->evaluate([$rule], bsiSubject('ACME', '-500.00'))->extractedCustomerCode)->toBeNull()
        ->and($engine->evaluate([$rule], bsiSubject('ACME', '50.00'))->extractedCustomerCode)->toBeNull()
        ->and($engine->evaluate([$rule], bsiSubject('ACME', '5000.00'))->extractedCustomerCode)->toBeNull()
        ->and($engine->evaluate([$rule], RuleSubject::fromArray(['description' => 'ACME', 'amount' => '500', 'currency' => 'CHF']))->extractedCustomerCode)->toBeNull();
});

test('a fee written in the narrative is taken as the fee of the line', function (): void {
    $rule = bsiRule(['pattern' => 'COMM\.?\s*EUR\s*([\d.,]+)', 'action_type' => 'extract_bank_fee', 'extraction_group' => '1']);

    $outcome = (new RegexRuleEngine)->evaluate([$rule], bsiSubject('Incasso carta COMM. EUR 2,50', '47.50'));

    expect($outcome->feeAmount)->toBe('2.5000')->and($outcome->classification)->toBe('bank_fee');
});

test('the match field selects the text and an invalid pattern is reported without stopping the others', function (): void {
    $engine = new RegexRuleEngine;
    $byIban = bsiRule(['match_field' => 'counterparty_iban', 'pattern' => '^CH93', 'action_type' => 'extract_customer_code', 'extraction_group' => '0']);
    $broken = bsiRule(['name' => 'broken', 'priority' => 1, 'pattern' => '(unclosed']);

    $outcome = $engine->evaluate([$broken, $byIban], bsiSubject('anything', '10', ['counterparty_iban' => 'CH9300762011623852957']));

    expect($outcome->extractedCustomerCode)->toBe('CH93')->and($outcome->errors)->toBe(['broken: regex_invalid']);

    $any = bsiRule(['match_field' => 'any', 'pattern' => 'E2E-\d+', 'action_type' => 'extract_invoice_ref', 'extraction_group' => '0']);
    expect($engine->evaluate([$any], bsiSubject('x', '10', ['reference' => 'E2E-991']))->extractedInvoiceRef)->toBe('E2E-991');
});

test('the live tester answers with positions, groups, extracted values and the simulated action, and reports an invalid pattern', function (): void {
    $tester = new RegexTesterService(new RegexRuleEngine);

    $answer = $tester->test(
        ['match_field' => 'description', 'pattern' => 'INV[ -]?(\d+)', 'action_type' => 'extract_invoice_ref', 'extraction_group' => '1'],
        [['index' => 0, 'description' => 'Payment inv-4711 thanks', 'amount' => '10'], ['index' => 1, 'description' => 'nothing here', 'amount' => '10']],
    );

    expect($answer['valid'])->toBeTrue()
        ->and($answer['results'][0]['matched'])->toBeTrue()
        ->and($answer['results'][0]['matched_text'])->toBe('inv-4711')
        ->and($answer['results'][0]['start'])->toBe(8)
        ->and($answer['results'][0]['length'])->toBe(8)
        ->and($answer['results'][0]['groups'])->toBe([1 => '4711'])
        ->and($answer['results'][0]['extracted'])->toBe('4711')
        ->and($answer['results'][0]['simulated']['invoice_ref'])->toBe('4711')
        ->and($answer['results'][1]['matched'])->toBeFalse()
        ->and($answer['results'][1]['simulated'])->toBeNull();

    $invalid = $tester->test(['match_field' => 'any', 'pattern' => '[a-', 'action_type' => 'ignore_line'], [['description' => 'x']]);
    expect($invalid['valid'])->toBeFalse()->and($invalid['error'])->toBe('regex_invalid')->and($invalid['results'])->toBe([]);
});
