<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * The prompts and the sample utterances of the voice assistants (Mod 121): the invocation name of the skill, the title and description of every intent
 * (Siri, Google and Alexa manifests), the synonyms of the slot values, the subjects of the CRM activities that a dictated note creates, and the phrases a
 * person says to trigger each intent. Utterances are keyed "<intent>.<n>" and use {slot} references. Each entry is [it, en, de, fr].
 */
final class VoiceAssistantPromptTexts
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function prompts(): array
    {
        return array_merge(self::manifest(), self::intentTitles(), self::slotSynonyms());
    }

    /**
     * Sample utterances per intent: [it, en, de, fr] lists, keyed "<intent>.<n>" in the output of utterances().
     *
     * @return array<string, array{0: list<string>, 1: list<string>, 2: list<string>, 3: list<string>}>
     */
    public static function utteranceSets(): array
    {
        return [
            'executive_morning_briefing' => [
                ['dammi il riepilogo del mattino', 'il briefing del mattino', 'come va oggi in azienda'],
                ['give me the morning briefing', 'morning briefing', 'how is the company doing today'],
                ['gib mir das Morgenbriefing', 'Morgenbriefing', 'wie läuft es heute im Unternehmen'],
                ['donne-moi le point du matin', 'le briefing du matin', 'comment va l\'entreprise aujourd\'hui'],
            ],
            'check_cash_liquidity' => [
                ['quanta liquidità abbiamo', 'qual è il saldo di cassa', 'saldo dei conti'],
                ['how much liquidity do we have', 'what is the cash balance', 'bank balance'],
                ['wie viel Liquidität haben wir', 'wie hoch ist der Kassenstand', 'Kontostand'],
                ['combien de liquidité avons-nous', 'quel est le solde de caisse', 'solde des comptes'],
            ],
            'check_monthly_revenue' => [
                ['qual è il fatturato del mese', 'quanto abbiamo fatturato questo mese', 'fatturato mensile'],
                ['what is this month revenue', 'how much did we invoice this month', 'monthly revenue'],
                ['wie hoch ist der Umsatz des Monats', 'wie viel haben wir diesen Monat fakturiert', 'Monatsumsatz'],
                ['quel est le chiffre d\'affaires du mois', 'combien avons-nous facturé ce mois-ci', 'chiffre d\'affaires mensuel'],
            ],
            'check_overdue_invoices' => [
                ['quante fatture sono scadute', 'fatture clienti scadute', 'chi non ha ancora pagato'],
                ['how many invoices are overdue', 'overdue customer invoices', 'who has not paid yet'],
                ['wie viele Rechnungen sind überfällig', 'überfällige Kundenrechnungen', 'wer hat noch nicht bezahlt'],
                ['combien de factures sont échues', 'factures clients échues', 'qui n\'a pas encore payé'],
            ],
            'clock_in_out_attendance' => [
                ['timbra {action}', 'registra la mia {action}', 'segna l\'{action}'],
                ['clock {action}', 'record my clock {action}', 'punch {action}'],
                ['stempel {action}', 'erfasse mein {action}', 'ich möchte {action} stempeln'],
                ['pointe {action}', 'enregistre mon pointage {action}', 'je veux pointer {action}'],
            ],
            'start_job_order_timer' => [
                ['avvia il timer sulla commessa {job}', 'inizia a lavorare sulla commessa {job}', 'parti con il timer per {job}'],
                ['start the timer on job order {job}', 'start working on job {job}', 'begin timing {job}'],
                ['starte den Timer für Auftrag {job}', 'beginne die Arbeit am Auftrag {job}', 'Timer starten für {job}'],
                ['démarre le chronomètre sur la commande {job}', 'commence à travailler sur la commande {job}', 'lance le chronomètre pour {job}'],
            ],
            'stop_job_order_timer' => [
                ['ferma il timer', 'stop al timer della commessa', 'ho finito con la commessa'],
                ['stop the timer', 'stop the job order timer', 'I am done with the job'],
                ['stoppe den Timer', 'beende den Auftragstimer', 'ich bin mit dem Auftrag fertig'],
                ['arrête le chronomètre', 'stoppe le chronomètre de la commande', 'j\'ai fini la commande'],
            ],
            'log_job_order_hours' => [
                ['registra {hours} ore sulla commessa {job}', 'registra {hours} ore di intervento dal cliente {job}', 'aggiungi {hours} ore a {job}'],
                ['log {hours} hours on job order {job}', 'register {hours} hours of work at customer {job}', 'add {hours} hours to {job}'],
                ['erfasse {hours} Stunden auf Auftrag {job}', 'buche {hours} Stunden Einsatz beim Kunden {job}', 'füge {hours} Stunden zu {job} hinzu'],
                ['saisis {hours} heures sur la commande {job}', 'enregistre {hours} heures d\'intervention chez le client {job}', 'ajoute {hours} heures à {job}'],
            ],
            'create_crm_visit_note' => [
                ['aggiungi una nota di visita per il cliente {customer} {note}', 'nota di visita per {customer} {note}', 'annota per {customer} {note}'],
                ['add a visit note for customer {customer} {note}', 'visit note for {customer} {note}', 'note for {customer} {note}'],
                ['füge eine Besuchsnotiz für Kunde {customer} hinzu {note}', 'Besuchsnotiz für {customer} {note}', 'notiere für {customer} {note}'],
                ['ajoute une note de visite pour le client {customer} {note}', 'note de visite pour {customer} {note}', 'note pour {customer} {note}'],
            ],
            'create_field_service_report_note' => [
                ['aggiungi una nota tecnica al ticket {ticket} {note}', 'nota di intervento sul ticket {ticket} {note}', 'detta una nota sul rapportino {ticket} {note}'],
                ['add a technical note to ticket {ticket} {note}', 'intervention note on ticket {ticket} {note}', 'dictate a note on service report {ticket} {note}'],
                ['füge dem Ticket {ticket} eine technische Notiz hinzu {note}', 'Einsatznotiz zum Ticket {ticket} {note}', 'diktiere eine Notiz zum Servicebericht {ticket} {note}'],
                ['ajoute une note technique au ticket {ticket} {note}', 'note d\'intervention sur le ticket {ticket} {note}', 'dicte une note sur le rapport {ticket} {note}'],
            ],
            'check_item_stock_availability' => [
                ['quanti pezzi di {item} abbiamo', 'disponibilità dell\'articolo {item}', 'dov\'è l\'articolo {item}'],
                ['how many {item} do we have', 'stock of item {item}', 'where is item {item}'],
                ['wie viele {item} haben wir', 'Bestand des Artikels {item}', 'wo liegt der Artikel {item}'],
                ['combien de {item} avons-nous', 'stock de l\'article {item}', 'où est l\'article {item}'],
            ],
            'get_next_pick_by_voice_task' => [
                ['qual è il prossimo prelievo', 'prossimo prelievo {mode}', 'dammi il prossimo lavoro'],
                ['what is the next pick', 'next pick {mode}', 'give me the next task'],
                ['was ist die nächste Kommission', 'nächste Kommission {mode}', 'gib mir den nächsten Auftrag'],
                ['quel est le prochain prélèvement', 'prochain prélèvement {mode}', 'donne-moi la prochaine tâche'],
            ],
            'confirm_pick_by_voice_task' => [
                ['conferma prelievo cifre {check_digit} quantità {quantity}', 'cifre di controllo {check_digit}', 'confermo {quantity} pezzi cifre {check_digit}'],
                ['confirm pick check digits {check_digit} quantity {quantity}', 'check digits {check_digit}', 'confirmed {quantity} pieces digits {check_digit}'],
                ['bestätige Entnahme Prüfziffern {check_digit} Menge {quantity}', 'Prüfziffern {check_digit}', 'bestätigt {quantity} Stück Ziffern {check_digit}'],
                ['confirme le prélèvement chiffres {check_digit} quantité {quantity}', 'chiffres de contrôle {check_digit}', 'confirmé {quantity} pièces chiffres {check_digit}'],
            ],
            'verify_spoken_security_pin' => [
                ['il mio pin è {pin}', 'pin {pin}', 'codice {pin}'],
                ['my pin is {pin}', 'pin {pin}', 'code {pin}'],
                ['meine PIN lautet {pin}', 'PIN {pin}', 'Code {pin}'],
                ['mon code pin est {pin}', 'pin {pin}', 'code {pin}'],
            ],
        ];
    }

    /**
     * The sample utterances of one language, keyed "<intent>.<n>".
     *
     * @return array<string, string>
     */
    public static function utterances(string $language): array
    {
        $index = self::index($language);
        $resolved = [];

        foreach (self::utteranceSets() as $intent => $sets) {
            foreach ($sets[$index] as $position => $phrase) {
                $resolved[$intent.'.'.($position + 1)] = $phrase;
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, string>
     */
    public static function promptsFor(string $language): array
    {
        $index = self::index($language);
        $resolved = [];

        foreach (self::prompts() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    private static function index(string $language): int
    {
        return match ($language) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported language [{$language}]."),
        };
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function manifest(): array
    {
        return [
            'manifest.invocation_name' => ['fattura facile', 'fattura facile', 'fattura facile', 'fattura facile'],
            'crm.note_subject' => ['Nota di visita vocale: :customer', 'Voice visit note: :customer', 'Sprach-Besuchsnotiz: :customer', 'Note de visite vocale : :customer'],
            'crm.follow_up_subject' => ['Follow-up con :customer', 'Follow-up with :customer', 'Nachfassen bei :customer', 'Suivi avec :customer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function intentTitles(): array
    {
        return [
            'intent.executive_morning_briefing.title' => ['Riepilogo del mattino', 'Morning briefing', 'Morgenbriefing', 'Point du matin'],
            'intent.executive_morning_briefing.description' => ['Liquidità, fatturato, scaduto clienti, pagamenti fornitori e approvazioni in un riepilogo parlato.', 'Liquidity, revenue, overdue receivables, supplier payments and approvals in a spoken briefing.', 'Liquidität, Umsatz, überfällige Forderungen, Lieferantenzahlungen und Freigaben als gesprochenes Briefing.', 'Liquidité, chiffre d\'affaires, créances échues, paiements fournisseurs et approbations en un point oral.'],
            'intent.check_cash_liquidity.title' => ['Liquidità', 'Liquidity', 'Liquidität', 'Liquidité'],
            'intent.check_cash_liquidity.description' => ['Saldo attuale di conti bancari e casse.', 'Current balance of bank accounts and cash registers.', 'Aktueller Stand der Bankkonten und Kassen.', 'Solde actuel des comptes bancaires et des caisses.'],
            'intent.check_monthly_revenue.title' => ['Fatturato del mese', 'Monthly revenue', 'Monatsumsatz', 'Chiffre d\'affaires du mois'],
            'intent.check_monthly_revenue.description' => ['Fatturato del mese in corso a confronto con lo stesso periodo del mese scorso.', 'Revenue of the current month against the same stretch of last month.', 'Umsatz des laufenden Monats im Vergleich zum gleichen Zeitraum des Vormonats.', 'Chiffre d\'affaires du mois en cours comparé à la même période du mois dernier.'],
            'intent.check_overdue_invoices.title' => ['Fatture scadute', 'Overdue invoices', 'Überfällige Rechnungen', 'Factures échues'],
            'intent.check_overdue_invoices.description' => ['Crediti scaduti e principali debitori.', 'Overdue receivables and top debtors.', 'Überfällige Forderungen und grösste Schuldner.', 'Créances échues et principaux débiteurs.'],
            'intent.clock_in_out_attendance.title' => ['Timbratura', 'Clock in or out', 'Stempeln', 'Pointage'],
            'intent.clock_in_out_attendance.description' => ['Inizia o termina il turno di presenza.', 'Start or end the attendance shift.', 'Anwesenheitsschicht beginnen oder beenden.', 'Commencer ou terminer le poste de présence.'],
            'intent.start_job_order_timer.title' => ['Avvia timer commessa', 'Start job order timer', 'Auftragstimer starten', 'Démarrer le chronomètre de commande'],
            'intent.start_job_order_timer.description' => ['Avvia il timer su una commessa per codice o cliente.', 'Start the timer on a job order by code or customer.', 'Timer für einen Auftrag nach Code oder Kunde starten.', 'Démarrer le chronomètre d\'une commande par code ou client.'],
            'intent.stop_job_order_timer.title' => ['Ferma timer commessa', 'Stop job order timer', 'Auftragstimer stoppen', 'Arrêter le chronomètre de commande'],
            'intent.stop_job_order_timer.description' => ['Ferma il timer e registra la durata.', 'Stop the timer and log the elapsed time.', 'Timer stoppen und die Dauer erfassen.', 'Arrêter le chronomètre et enregistrer la durée.'],
            'intent.log_job_order_hours.title' => ['Registra ore', 'Log hours', 'Stunden erfassen', 'Saisir des heures'],
            'intent.log_job_order_hours.description' => ['Registra ore direttamente su una commessa o un cliente.', 'Log hours directly on a job order or customer.', 'Stunden direkt auf einen Auftrag oder Kunden buchen.', 'Saisir des heures directement sur une commande ou un client.'],
            'intent.create_crm_visit_note.title' => ['Nota di visita', 'Visit note', 'Besuchsnotiz', 'Note de visite'],
            'intent.create_crm_visit_note.description' => ['Detta una nota dopo la visita e, se vuoi, un follow-up.', 'Dictate a note after the visit and, if you want, a follow-up.', 'Eine Notiz nach dem Besuch und auf Wunsch ein Nachfassen diktieren.', 'Dicter une note après la visite et, si vous voulez, un suivi.'],
            'intent.create_field_service_report_note.title' => ['Nota di intervento', 'Service report note', 'Servicenotiz', 'Note d\'intervention'],
            'intent.create_field_service_report_note.description' => ['Detta le note tecniche di un intervento su un ticket aperto.', 'Dictate the technical notes of an intervention on an open ticket.', 'Technische Notizen eines Einsatzes auf einem offenen Ticket diktieren.', 'Dicter les notes techniques d\'une intervention sur un ticket ouvert.'],
            'intent.check_item_stock_availability.title' => ['Disponibilità articolo', 'Item availability', 'Artikelverfügbarkeit', 'Disponibilité d\'un article'],
            'intent.check_item_stock_availability.description' => ['Giacenza disponibile e ubicazione di un articolo.', 'Available stock and location of an item.', 'Verfügbarer Bestand und Lagerplatz eines Artikels.', 'Stock disponible et emplacement d\'un article.'],
            'intent.get_next_pick_by_voice_task.title' => ['Prossimo prelievo', 'Next pick', 'Nächste Kommission', 'Prochain prélèvement'],
            'intent.get_next_pick_by_voice_task.description' => ['Legge il prossimo prelievo di magazzino o la prossima operazione di produzione.', 'Reads the next warehouse pick or the next production operation.', 'Liest die nächste Lagerentnahme oder den nächsten Fertigungsarbeitsgang vor.', 'Lit le prochain prélèvement de magasin ou la prochaine opération de production.'],
            'intent.confirm_pick_by_voice_task.title' => ['Conferma prelievo', 'Confirm pick', 'Entnahme bestätigen', 'Confirmer le prélèvement'],
            'intent.confirm_pick_by_voice_task.description' => ['Conferma il prelievo con le cifre di controllo e la quantità.', 'Confirms the pick with the check digits and the quantity.', 'Bestätigt die Entnahme mit Prüfziffern und Menge.', 'Confirme le prélèvement avec les chiffres de contrôle et la quantité.'],
            'intent.verify_spoken_security_pin.title' => ['PIN vocale', 'Voice PIN', 'Sprach-PIN', 'Code PIN vocal'],
            'intent.verify_spoken_security_pin.description' => ['Verifica il PIN vocale e riprende il comando in attesa.', 'Verifies the voice PIN and resumes the pending command.', 'Prüft die Sprach-PIN und setzt den wartenden Befehl fort.', 'Vérifie le code PIN vocal et reprend la commande en attente.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function slotSynonyms(): array
    {
        return [
            'slot.action.in' => ['entrata, inizio, arrivo, entro', 'in, start, arrival, begin', 'ein, Beginn, Ankunft, anfangen', 'arrivée, entrée, début, entre'],
            'slot.action.out' => ['uscita, fine, esco, termine', 'out, stop, end, leave', 'aus, Ende, Feierabend, gehen', 'départ, sortie, fin, sors'],
            'slot.mode.warehouse' => ['magazzino, prelievo, picking', 'warehouse, picking, pick', 'Lager, Kommissionierung, Entnahme', 'magasin, prélèvement, picking'],
            'slot.mode.production' => ['produzione, officina, reparto', 'production, shop floor, workshop', 'Produktion, Werkstatt, Fertigung', 'production, atelier, fabrication'],
        ];
    }
}
