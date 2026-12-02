<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\GoverningLaw;
use Modules\Contracts\Models\ContractClauseTemplate;

/**
 * Seeds global quad-lingual CLM clause templates including Art. 1341-1342 c.c. onerous clauses.
 */
final class ClmClauseTemplateSeeder extends Seeder
{
    public function run(): void
    {
        $templates = [
            [
                'code' => 'CLM-PAY-30',
                'category' => ClauseCategory::PaymentTerms,
                'governing_law' => GoverningLaw::CH_OR,
                'is_onerous_art_1341' => false,
                'sort_order' => 10,
                'title' => 'Payment Terms (30 Days Net)',
                'title_translations' => [
                    'it' => 'Termini di Pagamento (30 gg DFFM)',
                    'en' => 'Payment Terms (30 Days Net)',
                    'de' => 'Zahlungsbedingungen (30 Tage netto)',
                    'fr' => 'Conditions de paiement (30 jours net)',
                ],
                'body' => 'Invoices are payable within 30 calendar days from invoice date without deduction.',
                'body_translations' => [
                    'it' => 'Le fatture sono pagabili entro 30 giorni dalla data di emissione mediante bonifico bancario o QR-IBAN.',
                    'en' => 'Invoices are payable within 30 calendar days from invoice date without deduction.',
                    'de' => 'Rechnungen sind innerhalb von 30 Kalendertagen ab Rechnungsdatum ohne Abzug zahlbar.',
                    'fr' => 'Les factures sont payables dans un délai de 30 jours calendaires à compter de la date d’émission.',
                ],
            ],
            [
                'code' => 'CLM-AUTO-RENEW',
                'category' => ClauseCategory::AutoRenewal,
                'governing_law' => GoverningLaw::IT_CC,
                'is_onerous_art_1341' => true,
                'sort_order' => 20,
                'title' => 'Tacit Auto-Renewal Clause (Art. 1341 c.c.)',
                'title_translations' => [
                    'it' => 'Clausola di Tacito Rinnovo (Art. 1341 c.c.)',
                    'en' => 'Tacit Auto-Renewal Clause (Art. 1341 c.c.)',
                    'de' => 'Stillschweigende Verlängerungsklausel (Art. 1341 c.c.)',
                    'fr' => 'Clause de reconduction tacite (Art. 1341 c.c.)',
                ],
                'body' => 'Unless written termination notice is received at least 90 days before expiry, the agreement automatically renews for an equal term.',
                'body_translations' => [
                    'it' => 'In mancanza di disdetta scritta almeno 90 giorni prima della scadenza, il contratto si intende tacitamente rinnovato per un periodo equivalente (clausola soggetta a specifica approvazione ex art. 1341 c.c.).',
                    'en' => 'Unless written termination notice is received at least 90 days before expiry, the agreement automatically renews for an equal term (Art. 1341 c.c.).',
                    'de' => 'Sofern keine schriftliche Kündigung mindestens 90 Tage vor Ablauf eingeht, verlängert sich der Vertrag stillschweigend um denselben Zeitraum.',
                    'fr' => 'À défaut de résiliation écrite au moins 90 jours avant l’échéance, le contrat est tacitement reconduit pour une durée équivalente.',
                ],
            ],
            [
                'code' => 'CLM-LIAB-CAP',
                'category' => ClauseCategory::LiabilityCap,
                'governing_law' => GoverningLaw::IT_CC,
                'is_onerous_art_1341' => true,
                'sort_order' => 30,
                'title' => 'Limitation of Liability (Art. 1341 c.c.)',
                'title_translations' => [
                    'it' => 'Limitazione di Responsabilità (Art. 1341 c.c.)',
                    'en' => 'Limitation of Liability (Art. 1341 c.c.)',
                    'de' => 'Haftungsbegrenzung (Art. 1341 c.c.)',
                    'fr' => 'Limitation de responsabilité (Art. 1341 c.c.)',
                ],
                'body' => 'Aggregate liability is capped at 100% of annual fees paid, excluding willful misconduct or gross negligence.',
                'body_translations' => [
                    'it' => 'La responsabilità complessiva è limitata al 100% dei corrispettivi annuali pagati, salvo dolo o colpa grave (art. 1229 e 1341 c.c.).',
                    'en' => 'Aggregate liability is capped at 100% of annual fees paid, excluding willful misconduct or gross negligence.',
                    'de' => 'Die Gesamthaftung ist auf 100 % der jährlichen Vergütung begrenzt, ausgenommen Vorsatz und grobe Fahrlässigkeit.',
                    'fr' => 'La responsabilité globale est plafonnée à 100 % des redevances annuelles payées, hors faute lourde ou dol.',
                ],
            ],
            [
                'code' => 'CLM-JURISDICTION',
                'category' => ClauseCategory::Jurisdiction,
                'governing_law' => GoverningLaw::IT_CC,
                'is_onerous_art_1341' => true,
                'sort_order' => 40,
                'title' => 'Exclusive Jurisdiction & Venue (Art. 1341 c.c.)',
                'title_translations' => [
                    'it' => 'Foro Competente Esclusivo (Art. 1341 c.c.)',
                    'en' => 'Exclusive Jurisdiction & Venue (Art. 1341 c.c.)',
                    'de' => 'Ausschliesslicher Gerichtsstand (Art. 1341 c.c.)',
                    'fr' => 'For juridique exclusif (Art. 1341 c.c.)',
                ],
                'body' => 'Any dispute arising from this agreement shall be submitted exclusively to the competent court of the Provider seat.',
                'body_translations' => [
                    'it' => 'Per qualsiasi controversia relativa al presente contratto è competente in via esclusiva il Foro della sede del Fornitore (art. 1341 c.c.).',
                    'en' => 'Any dispute arising from this agreement shall be submitted exclusively to the competent court of the Provider seat.',
                    'de' => 'Für alle Streitigkeiten aus diesem Vertrag ist ausschliesslich das Gericht am Sitz des Anbieters zuständig.',
                    'fr' => 'Tout litige relatif au présent contrat relève de la compétence exclusive du tribunal du siège du Prestataire.',
                ],
            ],
            [
                'code' => 'CLM-SLA-999',
                'category' => ClauseCategory::SLA,
                'governing_law' => GoverningLaw::CH_OR,
                'is_onerous_art_1341' => false,
                'sort_order' => 50,
                'title' => 'Service Level Availability (99.9%)',
                'title_translations' => [
                    'it' => 'Livello di Servizio SLA (99.9%)',
                    'en' => 'Service Level Availability (99.9%)',
                    'de' => 'Service-Level-Verfügbarkeit (99.9 %)',
                    'fr' => 'Niveau de service SLA (99,9 %)',
                ],
                'body' => 'Provider guarantees 99.9% monthly uptime excluding scheduled maintenance windows.',
                'body_translations' => [
                    'it' => 'Il Fornitore garantisce una disponibilità mensile del servizio pari al 99,9%, escluse le finestre di manutenzione programmata.',
                    'en' => 'Provider guarantees 99.9% monthly uptime excluding scheduled maintenance windows.',
                    'de' => 'Der Anbieter garantiert eine monatliche Verfügbarkeit von 99,9 % abzüglich geplanter Wartungsfenster.',
                    'fr' => 'Le Prestataire garantit une disponibilité mensuelle de 99,9 %, hors fenêtres de maintenance planifiées.',
                ],
            ],
            [
                'code' => 'CLM-IDX-CH-LIK',
                'category' => ClauseCategory::Indexation,
                'governing_law' => GoverningLaw::CH_OR,
                'is_onerous_art_1341' => false,
                'sort_order' => 60,
                'title' => 'Swiss CPI (LIK) Annual Indexation',
                'title_translations' => [
                    'it' => 'Indicizzazione Annuale Indice Svizzero LIK',
                    'en' => 'Swiss CPI (LIK) Annual Indexation',
                    'de' => 'Jährliche Indexierung nach Landesindex (LIK)',
                    'fr' => 'Indexation annuelle selon l’indice suisse (IPC/LIK)',
                ],
                'body' => 'Annual fees are adjusted according to the Swiss Consumer Price Index (LIK / BFS) published in December.',
                'body_translations' => [
                    'it' => 'I corrispettivi annuali sono adeguati secondo la variazione dell’Indice nazionale dei prezzi al consumo (LIK / UST).',
                    'en' => 'Annual fees are adjusted according to the Swiss Consumer Price Index (LIK / BFS) published in December.',
                    'de' => 'Die jährliche Vergütung wird gemäss dem Landesindex der Konsumentenpreise (LIK / BFS) angepasst.',
                    'fr' => 'Les redevances annuelles sont ajustées selon l’indice suisse des prix à la consommation (IPC / OFS).',
                ],
            ],
            [
                'code' => 'CLM-IDX-IT-ISTAT',
                'category' => ClauseCategory::Indexation,
                'governing_law' => GoverningLaw::IT_CC,
                'is_onerous_art_1341' => false,
                'sort_order' => 70,
                'title' => 'Italian ISTAT FOI Annual Indexation',
                'title_translations' => [
                    'it' => 'Adeguamento Annuale ISTAT FOI',
                    'en' => 'Italian ISTAT FOI Annual Indexation',
                    'de' => 'Jährliche Anpassung nach ISTAT FOI',
                    'fr' => 'Indexation annuelle ISTAT FOI',
                ],
                'body' => 'Annual fees are updated on each renewal based on the Italian ISTAT FOI consumer price index.',
                'body_translations' => [
                    'it' => 'Il canone è aggiornato annualmente in base alla variazione dell’indice ISTAT FOI dei prezzi al consumo per le famiglie di operai e impiegati.',
                    'en' => 'Annual fees are updated on each renewal based on the Italian ISTAT FOI consumer price index.',
                    'de' => 'Die jährliche Gebühr wird gemäss dem italienischen ISTAT-FOI-Verbraucherpreisindex angepasst.',
                    'fr' => 'La redevance annuelle est révisée selon l’indice italien ISTAT FOI des prix à la consommation.',
                ],
            ],
        ];

        foreach ($templates as $tpl) {
            ContractClauseTemplate::withoutGlobalScopes()->updateOrCreate(
                ['tenant_id' => null, 'code' => $tpl['code']],
                [
                    'category' => $tpl['category'],
                    'governing_law' => $tpl['governing_law'],
                    'is_onerous_art_1341' => $tpl['is_onerous_art_1341'],
                    'sort_order' => $tpl['sort_order'],
                    'title' => $tpl['title'],
                    'title_translations' => $tpl['title_translations'],
                    'body' => $tpl['body'],
                    'body_translations' => $tpl['body_translations'],
                    'version' => 1,
                    'is_active' => true,
                ],
            );
        }
    }
}
