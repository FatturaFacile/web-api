<?php

declare(strict_types=1);

use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\OffsetUnit;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;
use Modules\CertifiedMailNlpGateway\Domain\Services\DaticertParser;
use Modules\CertifiedMailNlpGateway\Domain\Services\DeadlineCalculator;
use Modules\CertifiedMailNlpGateway\Domain\Services\HolidayCalendar;
use Modules\CertifiedMailNlpGateway\Domain\Services\LegalActNlpAnalyzer;
use Modules\CertifiedMailNlpGateway\Domain\Services\UrgencyClassifier;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\NlpAnalysis;

function cmAnalyze(string $text, ?Jurisdiction $hint = null): NlpAnalysis
{
    return (new LegalActNlpAnalyzer)->analyze($text, null, $hint);
}

test('an Italian cartella di pagamento is read: category, amount, VAT number, authority and the 60 day term', function (): void {
    $analysis = cmAnalyze("Agenzia delle Entrate-Riscossione. Si notifica la cartella di pagamento n. 097 2026 0012345678 per l'importo di EUR 12.450,00. P.IVA 01234567897.\nIl pagamento va effettuato entro 60 giorni dalla notifica.");

    expect($analysis->category)->toBe(ActCategory::TaxAssessmentCartella)
        ->and($analysis->language)->toBe('it')
        ->and($analysis->jurisdiction)->toBe(Jurisdiction::Italy)
        ->and($analysis->amount)->toBe('12450.00')->and($analysis->currency)->toBe('EUR')
        ->and($analysis->taxId)->toBe('IT01234567897')
        ->and($analysis->authority)->toBe('Agenzia delle Entrate-Riscossione')
        ->and($analysis->caseReference)->toBe('097 2026 0012345678')
        ->and($analysis->clauses)->toHaveCount(1)
        ->and($analysis->clauses[0]->value)->toBe(60)->and($analysis->clauses[0]->unit)->toBe(OffsetUnit::Days)->and($analysis->clauses[0]->explicit)->toBeTrue();
});

test('a German Zahlungsbefehl of a Betreibungsamt gives the ten day Rechtsvorschlag in Swiss francs', function (): void {
    $analysis = cmAnalyze("Zahlungsbefehl\nBetreibungsamt Lugano\nBetreibung Nr. 2026-123456\nForderung CHF 8'900.50 der CHE-123.456.789 MWST.\nRechtsvorschlag innert 10 Tagen seit Zustellung.");

    expect($analysis->category)->toBe(ActCategory::DebtEnforcementPrecetto)
        ->and($analysis->language)->toBe('de')->and($analysis->jurisdiction)->toBe(Jurisdiction::Switzerland)
        ->and($analysis->amount)->toBe('8900.50')->and($analysis->currency)->toBe('CHF')
        ->and($analysis->taxId)->toBe('CHE-123.456.789')
        ->and($analysis->caseReference)->toBe('2026-123456')
        ->and($analysis->clauses[0]->value)->toBe(10)->and($analysis->clauses[0]->jurisdiction)->toBe(Jurisdiction::Switzerland);
});

test('a French commandement de payer and an Italian precetto of the Ufficio di esecuzione are recognized', function (): void {
    $french = cmAnalyze("Commandement de payer de l'Office des poursuites de Genève, poursuite n° 202612345. Montant: 1'250.00 CHF. Opposition dans les 10 jours.");
    $italian = cmAnalyze('Ufficio di esecuzione di Lugano: precetto esecutivo per CHF 3’200.00. Opposizione entro 10 giorni dalla notifica.');

    expect($french->category)->toBe(ActCategory::DebtEnforcementPrecetto)->and($french->language)->toBe('fr')->and($french->amount)->toBe('1250.00')->and($french->caseReference)->toBe('202612345')
        ->and($italian->category)->toBe(ActCategory::DebtEnforcementPrecetto)->and($italian->jurisdiction)->toBe(Jurisdiction::Switzerland)->and($italian->amount)->toBe('3200.00');
});

test('a third party garnishment has an immediate effect and no day count', function (): void {
    $analysis = cmAnalyze('Atto di pignoramento presso terzi. Il terzo pignorato è tenuto a versare le somme. Importo 5.300,00 euro. N. pratica: 2026/PR/889');

    expect($analysis->category)->toBe(ActCategory::ThirdPartyGarnishment)
        ->and($analysis->amount)->toBe('5300.00')->and($analysis->caseReference)->toBe('2026/PR/889')
        ->and($analysis->clauses)->toHaveCount(1)->and($analysis->clauses[0]->immediate)->toBeTrue()->and($analysis->clauses[0]->value)->toBeNull();
});

test('the statutory term of the kind of act applies when the text names none', function (): void {
    $cartella = cmAnalyze('Avviso di accertamento notificato dall’Agenzia delle Entrate.');
    $mahnung = cmAnalyze('Diffida ad adempiere ai sensi dell’art. 1454 c.c.');
    $decree = cmAnalyze('Decreto ingiuntivo del Tribunale di Milano.');

    expect($cartella->clauses[0]->ruleCode)->toBe('it_dlgs546_art21_ricorso_60d')->and($cartella->clauses[0]->explicit)->toBeFalse()
        ->and($mahnung->clauses[0]->value)->toBe(15)
        ->and($decree->clauses[0]->value)->toBe(40);
});

test('an ordinary communication is not an act and has no deadline', function (): void {
    $analysis = cmAnalyze('Gentile cliente, la riunione è confermata per giovedì. Cordiali saluti.');

    expect($analysis->category)->toBe(ActCategory::OrdinaryCertifiedComm)->and($analysis->clauses)->toBe([])->and($analysis->amount)->toBeNull();
});

test('amounts are read in the European, Swiss and English number formats and the largest one wins', function (): void {
    expect(cmAnalyze('Importo EUR 1.234,50 e EUR 12.450,00')->amount)->toBe('12450.00')
        ->and(cmAnalyze('Amount €1,234.50')->amount)->toBe('1234.50')
        ->and(cmAnalyze("Betrag Fr. 8'900.50")->amount)->toBe('8900.50')
        ->and(cmAnalyze('Totale 2.500,00 euro')->currency)->toBe('EUR');
});

test('the English termination notice and the English formal notice are recognized', function (): void {
    expect(cmAnalyze('Notice of termination of the contract effective within 30 days.')->category)->toBe(ActCategory::ContractTermination)
        ->and(cmAnalyze('This is a formal notice. Please pay within 14 days.')->category)->toBe(ActCategory::FormalNoticeDiffida);
});

test('the Easter dependent holidays of Italy and Switzerland are computed', function (): void {
    $calendar = new HolidayCalendar;

    expect($calendar->holidays(Jurisdiction::Italy, 2027))->toContain('2027-03-29', '2027-04-25', '2027-06-02')
        ->and($calendar->holidays(Jurisdiction::Switzerland, 2027))->toContain('2027-03-26', '2027-03-29', '2027-05-06', '2027-05-17', '2027-08-01');
});

test('a term that ends on a weekend or a holiday moves to the next working day of the jurisdiction', function (): void {
    $calculator = new DeadlineCalculator;

    // Notified Friday 15 January 2027: 10 days end on Monday 25 January 2027 (working day), 8 days end on Sunday 23 January and move to Monday 25 January.
    $plain = $calculator->compute(new DateTimeImmutable('2027-01-15'), 10, OffsetUnit::Days, Jurisdiction::Switzerland);
    $weekend = $calculator->compute(new DateTimeImmutable('2027-01-15'), 8, OffsetUnit::Days, Jurisdiction::Italy);
    // Notified 19 March 2027, 7 days end on Friday 26 March 2027: Good Friday in Switzerland moves it to Tuesday 30 March (Easter Monday is 29 March), Italy stays.
    $goodFriday = $calculator->compute(new DateTimeImmutable('2027-03-19'), 7, OffsetUnit::Days, Jurisdiction::Switzerland);
    $italy = $calculator->compute(new DateTimeImmutable('2027-03-19'), 7, OffsetUnit::Days, Jurisdiction::Italy);

    expect($plain->dueDate->format('Y-m-d'))->toBe('2027-01-25')->and($plain->calendarAdjusted)->toBeFalse()
        ->and($weekend->rawDueDate->format('Y-m-d'))->toBe('2027-01-23')->and($weekend->dueDate->format('Y-m-d'))->toBe('2027-01-25')->and($weekend->calendarAdjusted)->toBeTrue()
        ->and($goodFriday->dueDate->format('Y-m-d'))->toBe('2027-03-30')
        ->and($italy->dueDate->format('Y-m-d'))->toBe('2027-03-26');
});

test('a term in months ends on the same day number or on the last day of a shorter month', function (): void {
    $calculator = new DeadlineCalculator;

    expect($calculator->compute(new DateTimeImmutable('2027-01-29'), 1, OffsetUnit::Months, Jurisdiction::Italy)->rawDueDate->format('Y-m-d'))->toBe('2027-02-28')
        ->and($calculator->compute(new DateTimeImmutable('2027-01-15'), 3, OffsetUnit::Months, Jurisdiction::Italy)->rawDueDate->format('Y-m-d'))->toBe('2027-04-15')
        ->and($calculator->immediate(new DateTimeImmutable('2027-01-18 14:00'))->dueDate->format('Y-m-d'))->toBe('2027-01-18');
});

test('the traffic light follows the days that remain: red up to five, amber up to fifteen, green beyond, black once expired', function (): void {
    $classifier = new UrgencyClassifier;
    $now = new DateTimeImmutable('2027-01-18 09:00:00');
    $in = static fn (int $days): DateTimeImmutable => $now->modify("+{$days} days")->setTime(23, 59, 59);

    expect($classifier->classify($now, $in(30)))->toBe(UrgencyLevel::NormalGreen)
        ->and($classifier->classify($now, $in(16)))->toBe(UrgencyLevel::NormalGreen)
        ->and($classifier->classify($now, $in(15)))->toBe(UrgencyLevel::WarningAmber)
        ->and($classifier->classify($now, $in(6)))->toBe(UrgencyLevel::WarningAmber)
        ->and($classifier->classify($now, $in(5)))->toBe(UrgencyLevel::CriticalRed)
        ->and($classifier->classify($now, $in(0)))->toBe(UrgencyLevel::CriticalRed)
        ->and($classifier->classify($now, $in(-1)))->toBe(UrgencyLevel::ExpiredBlack)
        ->and($classifier->classify($now, $in(40), immediate: true))->toBe(UrgencyLevel::CriticalRed)
        ->and($classifier->classify($now, $in(-3), immediate: true))->toBe(UrgencyLevel::CriticalRed)
        ->and($classifier->classify($now, $in(-3), resolved: true))->toBe(UrgencyLevel::CriticalRed);
});

test('daticert.xml is parsed: type, certified sender and recipients, provider, legal date and identifier', function (): void {
    $xml = '<?xml version="1.0"?><postacert tipo="avvenuta-consegna" errore="nessuno"><intestazione><mittente>a@pec.it</mittente><destinatari tipo="certificato">b@pec.it</destinatari>'
        .'<destinatari tipo="esterno">c@pec.it</destinatari><oggetto>Oggetto</oggetto></intestazione><dati><gestore-emittente>Aruba</gestore-emittente>'
        .'<data zona="+0100"><giorno>15/01/2027</giorno><ora>10:15:00</ora></data><identificativo>opec1</identificativo><msgid>&lt;m1&gt;</msgid><ricevuta tipo="completa"/></dati></postacert>';
    $parsed = (new DaticertParser)->parse($xml);

    expect($parsed)->not->toBeNull()
        ->and($parsed->type)->toBe('avvenuta-consegna')->and($parsed->sender)->toBe('a@pec.it')->and($parsed->recipients)->toBe(['b@pec.it', 'c@pec.it'])
        ->and($parsed->issuer)->toBe('Aruba')->and($parsed->identifier)->toBe('opec1')->and($parsed->receiptMode)->toBe('completa')
        ->and($parsed->issuedAt?->format('Y-m-d H:i:sP'))->toBe('2027-01-15 10:15:00+01:00')
        ->and(ReceiptType::fromDaticert($parsed->type))->toBe(ReceiptType::AvvenutaConsegna);
});

test('a document that is not a daticert is refused', function (): void {
    $parser = new DaticertParser;

    expect($parser->parse(''))->toBeNull()->and($parser->parse('<other/>'))->toBeNull()->and($parser->parse('not xml'))->toBeNull();
});

test('the delivery and failure receipts are told apart', function (): void {
    expect(ReceiptType::AvvenutaConsegna->isDelivery())->toBeTrue()->and(ReceiptType::DeliveryReceipt->isDelivery())->toBeTrue()
        ->and(ReceiptType::Accettazione->isAcceptance())->toBeTrue()->and(ReceiptType::DispatchReceipt->isAcceptance())->toBeTrue()
        ->and(ReceiptType::MancataConsegna->isFailure())->toBeTrue()->and(ReceiptType::DeliveryFailure->isFailure())->toBeTrue()
        ->and(ReceiptType::fromDaticert('errore-consegna'))->toBe(ReceiptType::MancataConsegna)
        ->and(ReceiptType::fromDaticert('posta-certificata'))->toBeNull();
});
