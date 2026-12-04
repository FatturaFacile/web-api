<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * The spoken answers of the voice assistants (Mod 121): session and error sentences, the Voice PIN dialogue, and the answers of the fourteen intents.
 * Each entry is [it, en, de, fr]; the Italian text serves it-IT and it-CH, the German text de-CH and the French text fr-CH. Placeholders are Laravel style
 * words (":amount"): the renderer fills them with plain text on a screen and with SSML (pauses, say-as) on a speaker. Currency words are spoken by the
 * money.* entries. Legal and technical acronyms (PIN, SDI, IBAN) stay untranslated.
 */
final class VoiceAssistantSpokenTexts
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::session(),
            self::errors(),
            self::pin(),
            self::units(),
            self::executive(),
            self::timeAndAttendance(),
            self::crmAndService(),
            self::warehouse(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $language): array
    {
        $index = match ($language) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported language [{$language}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function session(): array
    {
        return [
            'session.welcome' => ['Ciao :name, sono l\'assistente di FatturaFacile. Come posso aiutarti?', 'Hello :name, this is the FatturaFacile assistant. How can I help?', 'Hallo :name, hier ist der FatturaFacile-Assistent. Wie kann ich helfen?', 'Bonjour :name, voici l\'assistant FatturaFacile. Comment puis-je vous aider ?'],
            'session.help' => ['Puoi chiedermi il riepilogo del mattino, la liquidità, il fatturato, le fatture scadute, di timbrare, di avviare o fermare il timer di una commessa, di registrare ore, di dettare una nota, la disponibilità di un articolo o il prossimo prelievo.', 'You can ask for the morning briefing, the liquidity, the revenue, the overdue invoices, to clock in or out, to start or stop a job order timer, to log hours, to dictate a note, the stock of an item or the next pick.', 'Sie können das Morgenbriefing, die Liquidität, den Umsatz, die überfälligen Rechnungen, das Ein- oder Ausstempeln, den Timer eines Auftrags, die Stundenerfassung, ein Diktat, den Lagerbestand eines Artikels oder die nächste Kommission verlangen.', 'Vous pouvez demander le point du matin, la liquidité, le chiffre d\'affaires, les factures échues, de pointer, de démarrer ou d\'arrêter le chronomètre d\'une commande, de saisir des heures, de dicter une note, le stock d\'un article ou le prochain prélèvement.'],
            'session.goodbye' => ['A presto.', 'Goodbye.', 'Auf Wiedersehen.', 'À bientôt.'],
            'session.fallback' => ['Non ho capito il comando. Prova a dire aiuto per sentire cosa posso fare.', 'I did not understand the command. Say help to hear what I can do.', 'Ich habe den Befehl nicht verstanden. Sagen Sie Hilfe, um zu hören, was ich kann.', 'Je n\'ai pas compris la commande. Dites aide pour savoir ce que je peux faire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'error.account_unavailable' => ['Questo collegamento non è più attivo. Collega di nuovo l\'account dall\'app FatturaFacile.', 'This link is no longer active. Link the account again from the FatturaFacile app.', 'Diese Verknüpfung ist nicht mehr aktiv. Verknüpfen Sie das Konto erneut in der FatturaFacile-App.', 'Cette association n\'est plus active. Associez à nouveau le compte depuis l\'application FatturaFacile.'],
            'error.link_account' => ['Per usare FatturaFacile devi collegare il tuo account. Apri l\'app Alexa e completa il collegamento.', 'To use FatturaFacile you need to link your account. Open the assistant app and complete the linking.', 'Um FatturaFacile zu nutzen, müssen Sie Ihr Konto verknüpfen. Öffnen Sie die Assistenten-App und schliessen Sie die Verknüpfung ab.', 'Pour utiliser FatturaFacile, vous devez associer votre compte. Ouvrez l\'application de l\'assistant et terminez l\'association.'],
            'error.intent_not_allowed' => ['Hai disattivato questo comando per questo dispositivo. Puoi riattivarlo nelle impostazioni dell\'assistente vocale.', 'You have turned this command off for this device. You can turn it on again in the voice assistant settings.', 'Sie haben diesen Befehl für dieses Gerät deaktiviert. Sie können ihn in den Einstellungen des Sprachassistenten wieder aktivieren.', 'Vous avez désactivé cette commande pour cet appareil. Vous pouvez la réactiver dans les paramètres de l\'assistant vocal.'],
            'error.permission_denied' => ['Il tuo ruolo in azienda non consente questa operazione.', 'Your role in the company does not allow this operation.', 'Ihre Rolle im Unternehmen erlaubt diesen Vorgang nicht.', 'Votre rôle dans l\'entreprise ne permet pas cette opération.'],
            'error.not_supported' => ['Questo comando non è ancora disponibile.', 'This command is not available yet.', 'Dieser Befehl ist noch nicht verfügbar.', 'Cette commande n\'est pas encore disponible.'],
            'error.execution_failed' => ['Qualcosa è andato storto e non ho potuto eseguire il comando. Riprova tra poco.', 'Something went wrong and I could not run the command. Please try again shortly.', 'Etwas ist schiefgelaufen und ich konnte den Befehl nicht ausführen. Bitte versuchen Sie es gleich noch einmal.', 'Un problème est survenu et je n\'ai pas pu exécuter la commande. Réessayez dans un instant.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pin(): array
    {
        return [
            'pin.required' => ['Per proseguire dimmi il tuo PIN vocale.', 'To continue, tell me your voice PIN.', 'Um fortzufahren, nennen Sie mir Ihre Sprach-PIN.', 'Pour continuer, dites-moi votre code PIN vocal.'],
            'pin.required_reprompt' => ['Dimmi il tuo PIN vocale, da quattro a sei cifre.', 'Tell me your voice PIN, four to six digits.', 'Nennen Sie mir Ihre Sprach-PIN, vier bis sechs Ziffern.', 'Dites-moi votre code PIN vocal, de quatre à six chiffres.'],
            'pin.ask' => ['Qual è il tuo PIN vocale?', 'What is your voice PIN?', 'Wie lautet Ihre Sprach-PIN?', 'Quel est votre code PIN vocal ?'],
            'pin.accepted' => ['PIN corretto.', 'PIN accepted.', 'PIN korrekt.', 'PIN correct.'],
            'pin.accepted_nothing_pending' => ['PIN corretto. Cosa posso fare per te?', 'PIN accepted. What can I do for you?', 'PIN korrekt. Was kann ich für Sie tun?', 'PIN correct. Que puis-je faire pour vous ?'],
            'pin.invalid' => ['PIN errato. Ti restano :attempts tentativi.', 'Wrong PIN. You have :attempts attempts left.', 'Falsche PIN. Sie haben noch :attempts Versuche.', 'PIN incorrect. Il vous reste :attempts essais.'],
            'pin.locked' => ['Il PIN vocale è bloccato per altri :minutes minuti. Riprova più tardi o reimpostalo dall\'app.', 'The voice PIN is locked for another :minutes minutes. Try again later or reset it in the app.', 'Die Sprach-PIN ist noch :minutes Minuten gesperrt. Versuchen Sie es später oder setzen Sie sie in der App zurück.', 'Le code PIN vocal est bloqué pendant encore :minutes minutes. Réessayez plus tard ou réinitialisez-le dans l\'application.'],
            'pin.locked_now' => ['Troppi tentativi errati. Il PIN vocale è bloccato per :minutes minuti.', 'Too many wrong attempts. The voice PIN is locked for :minutes minutes.', 'Zu viele Fehlversuche. Die Sprach-PIN ist für :minutes Minuten gesperrt.', 'Trop d\'essais incorrects. Le code PIN vocal est bloqué pendant :minutes minutes.'],
            'pin.not_set' => ['Non hai ancora impostato un PIN vocale. Impostalo nell\'app FatturaFacile per usare questo comando.', 'You have not set a voice PIN yet. Set it in the FatturaFacile app to use this command.', 'Sie haben noch keine Sprach-PIN festgelegt. Legen Sie sie in der FatturaFacile-App fest, um diesen Befehl zu nutzen.', 'Vous n\'avez pas encore défini de code PIN vocal. Définissez-le dans l\'application FatturaFacile pour utiliser cette commande.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function units(): array
    {
        return [
            'money.CHF' => ['franchi', 'Swiss francs', 'Franken', 'francs'],
            'money.EUR' => ['euro', 'euros', 'Euro', 'euros'],
            'money.and' => ['e', 'and', 'und', 'et'],
            'money.minus' => ['meno', 'minus', 'minus', 'moins'],
            'time.hours' => ['ore', 'hours', 'Stunden', 'heures'],
            'time.minutes' => ['minuti', 'minutes', 'Minuten', 'minutes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function executive(): array
    {
        return [
            'briefing.intro' => ['Buongiorno :name, ecco il riepilogo.', 'Good morning :name, here is your briefing.', 'Guten Morgen :name, hier ist Ihr Briefing.', 'Bonjour :name, voici votre point du matin.'],
            'briefing.cash' => ['La liquidità disponibile è di :amount.', 'The available liquidity is :amount.', 'Die verfügbare Liquidität beträgt :amount.', 'La liquidité disponible est de :amount.'],
            'briefing.revenue_up' => ['Il fatturato del mese è di :amount, in aumento rispetto ai :previous dello stesso periodo del mese scorso.', 'Revenue this month is :amount, up from :previous in the same stretch of last month.', 'Der Umsatz des Monats beträgt :amount, mehr als die :previous im gleichen Zeitraum des Vormonats.', 'Le chiffre d\'affaires du mois est de :amount, en hausse par rapport aux :previous de la même période du mois dernier.'],
            'briefing.revenue_down' => ['Il fatturato del mese è di :amount, in calo rispetto ai :previous dello stesso periodo del mese scorso.', 'Revenue this month is :amount, down from :previous in the same stretch of last month.', 'Der Umsatz des Monats beträgt :amount, weniger als die :previous im gleichen Zeitraum des Vormonats.', 'Le chiffre d\'affaires du mois est de :amount, en baisse par rapport aux :previous de la même période du mois dernier.'],
            'briefing.revenue_flat' => ['Il fatturato del mese è di :amount, in linea con lo stesso periodo del mese scorso.', 'Revenue this month is :amount, in line with the same stretch of last month.', 'Der Umsatz des Monats beträgt :amount, im Einklang mit dem gleichen Zeitraum des Vormonats.', 'Le chiffre d\'affaires du mois est de :amount, en ligne avec la même période du mois dernier.'],
            'briefing.overdue' => ['Ci sono :count fatture clienti scadute per :amount. Il debitore principale è :debtor.', 'There are :count overdue customer invoices for :amount. The main debtor is :debtor.', 'Es gibt :count überfällige Kundenrechnungen über :amount. Der grösste Schuldner ist :debtor.', 'Il y a :count factures clients échues pour :amount. Le principal débiteur est :debtor.'],
            'briefing.payables' => ['Nei prossimi :days giorni scadono :count pagamenti ai fornitori per :amount.', 'In the next :days days, :count supplier payments fall due for :amount.', 'In den nächsten :days Tagen werden :count Lieferantenzahlungen über :amount fällig.', 'Dans les :days prochains jours, :count paiements fournisseurs arrivent à échéance pour :amount.'],
            'briefing.approvals' => ['Hai :count approvazioni in attesa.', 'You have :count approvals waiting.', 'Sie haben :count Freigaben in Wartestellung.', 'Vous avez :count approbations en attente.'],
            'briefing.nothing' => ['Non ci sono dati finanziari o approvazioni da riferire oggi.', 'There is no financial data or approval to report today.', 'Heute gibt es keine Finanzdaten oder Freigaben zu melden.', 'Il n\'y a aujourd\'hui ni données financières ni approbations à signaler.'],
            'briefing.closing' => ['Questo è tutto per ora.', 'That is all for now.', 'Das ist alles für jetzt.', 'C\'est tout pour le moment.'],
            'cash.balance' => ['La liquidità attuale, su :accounts conti attivi e casse, è di :amount.', 'The current liquidity, across :accounts active accounts and cash registers, is :amount.', 'Die aktuelle Liquidität auf :accounts aktiven Konten und Kassen beträgt :amount.', 'La liquidité actuelle, sur :accounts comptes actifs et caisses, est de :amount.'],
            'cash.none' => ['Non risultano conti bancari o casse attivi.', 'There are no active bank accounts or cash registers.', 'Es sind keine aktiven Bankkonten oder Kassen vorhanden.', 'Aucun compte bancaire ni aucune caisse actifs.'],
            'revenue.up' => ['Il fatturato del mese è di :amount, in aumento rispetto ai :previous dello stesso periodo del mese scorso.', 'Revenue this month is :amount, up from :previous in the same stretch of last month.', 'Der Umsatz des Monats beträgt :amount, mehr als die :previous im gleichen Zeitraum des Vormonats.', 'Le chiffre d\'affaires du mois est de :amount, en hausse par rapport aux :previous de la même période du mois dernier.'],
            'revenue.down' => ['Il fatturato del mese è di :amount, in calo rispetto ai :previous dello stesso periodo del mese scorso.', 'Revenue this month is :amount, down from :previous in the same stretch of last month.', 'Der Umsatz des Monats beträgt :amount, weniger als die :previous im gleichen Zeitraum des Vormonats.', 'Le chiffre d\'affaires du mois est de :amount, en baisse par rapport aux :previous de la même période du mois dernier.'],
            'revenue.flat' => ['Il fatturato del mese è di :amount, in linea con lo stesso periodo del mese scorso.', 'Revenue this month is :amount, in line with the same stretch of last month.', 'Der Umsatz des Monats beträgt :amount, im Einklang mit dem gleichen Zeitraum des Vormonats.', 'Le chiffre d\'affaires du mois est de :amount, en ligne avec la même période du mois dernier.'],
            'revenue.no_comparison' => ['Il fatturato del mese è di :amount. Il mese scorso non c\'è un termine di confronto.', 'Revenue this month is :amount. There is nothing to compare with last month.', 'Der Umsatz des Monats beträgt :amount. Für den Vormonat gibt es keinen Vergleich.', 'Le chiffre d\'affaires du mois est de :amount. Il n\'y a pas de comparaison avec le mois dernier.'],
            'revenue.none' => ['Non ci sono ancora fatture emesse questo mese.', 'No invoices have been issued yet this month.', 'In diesem Monat wurden noch keine Rechnungen gestellt.', 'Aucune facture n\'a encore été émise ce mois-ci.'],
            'overdue.summary' => ['Hai :count fatture clienti scadute per un totale di :amount.', 'You have :count overdue customer invoices for a total of :amount.', 'Sie haben :count überfällige Kundenrechnungen mit einem Gesamtbetrag von :amount.', 'Vous avez :count factures clients échues pour un total de :amount.'],
            'overdue.debtor' => ['Numero :rank, :name, per :amount.', 'Number :rank, :name, for :amount.', 'Nummer :rank, :name, mit :amount.', 'Numéro :rank, :name, pour :amount.'],
            'overdue.none' => ['Non ci sono fatture clienti scadute. Ottimo lavoro.', 'There are no overdue customer invoices. Well done.', 'Es gibt keine überfälligen Kundenrechnungen. Gut gemacht.', 'Il n\'y a aucune facture client échue. Bon travail.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function timeAndAttendance(): array
    {
        return [
            'attendance.clock_in' => ['Buon lavoro :name. Ho registrato l\'entrata alle :time.', 'Have a good shift :name. I recorded your clock in at :time.', 'Gute Schicht :name. Ich habe Ihr Einstempeln um :time erfasst.', 'Bon travail :name. J\'ai enregistré votre arrivée à :time.'],
            'attendance.clock_out' => ['A presto :name. Ho registrato l\'uscita alle :time.', 'See you soon :name. I recorded your clock out at :time.', 'Bis bald :name. Ich habe Ihr Ausstempeln um :time erfasst.', 'À bientôt :name. J\'ai enregistré votre départ à :time.'],
            'attendance.already_in' => ['Risulti già in servizio.', 'You are already clocked in.', 'Sie sind bereits eingestempelt.', 'Vous êtes déjà pointé.'],
            'attendance.already_out' => ['Risulti già fuori servizio.', 'You are already clocked out.', 'Sie sind bereits ausgestempelt.', 'Vous avez déjà pointé votre départ.'],
            'attendance.no_employee' => ['Il tuo utente non è collegato a una scheda dipendente, quindi non posso timbrare.', 'Your user is not linked to an employee record, so I cannot clock you.', 'Ihr Benutzer ist keiner Mitarbeiterkarte zugeordnet, daher kann ich nicht stempeln.', 'Votre utilisateur n\'est pas lié à une fiche employé, je ne peux donc pas pointer.'],
            'attendance.rejected' => ['Non ho potuto registrare la timbratura: :reason', 'I could not record the punch: :reason', 'Ich konnte die Stempelung nicht erfassen: :reason', 'Je n\'ai pas pu enregistrer le pointage : :reason'],
            'job.timer_started' => ['Timer avviato sulla commessa :job.', 'Timer started on job order :job.', 'Timer für den Auftrag :job gestartet.', 'Chronomètre démarré sur la commande :job.'],
            'job.previous_timer_logged' => ['Il timer precedente è stato fermato e registrato per :hours ore.', 'The previous timer was stopped and logged for :hours hours.', 'Der vorherige Timer wurde gestoppt und mit :hours Stunden erfasst.', 'Le chronomètre précédent a été arrêté et enregistré pour :hours heures.'],
            'job.timer_stopped' => ['Timer fermato su :job. Ho registrato :duration.', 'Timer stopped on :job. I logged :duration.', 'Timer für :job gestoppt. Ich habe :duration erfasst.', 'Chronomètre arrêté sur :job. J\'ai enregistré :duration.'],
            'job.timer_not_running' => ['Non c\'è nessun timer in corso.', 'There is no timer running.', 'Es läuft kein Timer.', 'Aucun chronomètre n\'est en cours.'],
            'job.no_employee' => ['Il tuo utente non è collegato a una scheda dipendente, quindi non posso registrare tempi.', 'Your user is not linked to an employee record, so I cannot log time.', 'Ihr Benutzer ist keiner Mitarbeiterkarte zugeordnet, daher kann ich keine Zeit erfassen.', 'Votre utilisateur n\'est pas lié à une fiche employé, je ne peux donc pas saisir de temps.'],
            'job.ask_job' => ['Su quale commessa o cliente?', 'On which job order or customer?', 'Für welchen Auftrag oder Kunden?', 'Sur quelle commande ou quel client ?'],
            'job.not_found' => ['Non trovo nessuna commessa aperta per :query.', 'I cannot find an open job order for :query.', 'Ich finde keinen offenen Auftrag für :query.', 'Je ne trouve aucune commande ouverte pour :query.'],
            'job.ambiguous' => ['Ho trovato :count commesse, tra cui :names. Quale intendi?', 'I found :count job orders, among them :names. Which one do you mean?', 'Ich habe :count Aufträge gefunden, darunter :names. Welchen meinen Sie?', 'J\'ai trouvé :count commandes, dont :names. Laquelle voulez-vous ?'],
            'job.cannot_start' => ['La commessa :job non accetta più tempi.', 'The job order :job no longer accepts time.', 'Der Auftrag :job nimmt keine Zeiten mehr an.', 'La commande :job n\'accepte plus de temps.'],
            'job.ask_hours' => ['Quante ore vuoi registrare?', 'How many hours do you want to log?', 'Wie viele Stunden möchten Sie erfassen?', 'Combien d\'heures voulez-vous saisir ?'],
            'job.hours_invalid' => ['Non posso registrare :hours ore: il valore deve essere tra zero e ventiquattro.', 'I cannot log :hours hours: the value must be between zero and twenty-four.', ':hours Stunden kann ich nicht erfassen: Der Wert muss zwischen null und vierundzwanzig liegen.', 'Je ne peux pas saisir :hours heures : la valeur doit être comprise entre zéro et vingt-quatre.'],
            'job.hours_logged' => ['Ho registrato :hours ore su :job.', 'I logged :hours hours on :job.', 'Ich habe :hours Stunden auf :job erfasst.', 'J\'ai saisi :hours heures sur :job.'],
            'job.hours_rejected' => ['Non ho potuto registrare le ore su :job: il foglio ore della settimana non è modificabile.', 'I could not log the hours on :job: the timesheet of the week cannot be edited.', 'Ich konnte die Stunden auf :job nicht erfassen: Das Stundenblatt der Woche ist nicht änderbar.', 'Je n\'ai pas pu saisir les heures sur :job : la feuille de temps de la semaine n\'est pas modifiable.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function crmAndService(): array
    {
        return [
            'crm.ask_customer' => ['Per quale cliente è la nota?', 'Which customer is the note for?', 'Für welchen Kunden ist die Notiz?', 'Pour quel client est la note ?'],
            'crm.ask_note' => ['Cosa vuoi annotare per :customer?', 'What do you want to note down for :customer?', 'Was möchten Sie für :customer notieren?', 'Que voulez-vous noter pour :customer ?'],
            'crm.customer_not_found' => ['Non trovo nessun cliente o lead chiamato :query.', 'I cannot find a customer or lead called :query.', 'Ich finde keinen Kunden oder Lead mit dem Namen :query.', 'Je ne trouve aucun client ou prospect nommé :query.'],
            'crm.customer_ambiguous' => ['Ho trovato :count clienti, tra cui :names. Quale intendi?', 'I found :count customers, among them :names. Which one do you mean?', 'Ich habe :count Kunden gefunden, darunter :names. Welchen meinen Sie?', 'J\'ai trouvé :count clients, dont :names. Lequel voulez-vous ?'],
            'crm.note_created' => ['Nota salvata sulla scheda di :customer.', 'Note saved on the record of :customer.', 'Notiz auf der Karte von :customer gespeichert.', 'Note enregistrée sur la fiche de :customer.'],
            'crm.note_created_follow_up' => ['Nota salvata sulla scheda di :customer e attività di follow-up creata per il :date.', 'Note saved on the record of :customer and a follow-up task created for :date.', 'Notiz auf der Karte von :customer gespeichert und Folgeaufgabe für den :date erstellt.', 'Note enregistrée sur la fiche de :customer et tâche de suivi créée pour le :date.'],
            'crm.note_rejected' => ['Non ho potuto salvare la nota su :customer.', 'I could not save the note on :customer.', 'Ich konnte die Notiz zu :customer nicht speichern.', 'Je n\'ai pas pu enregistrer la note sur :customer.'],
            'fsr.ask_ticket' => ['Su quale ticket o rapportino?', 'On which ticket or service report?', 'Auf welchem Ticket oder Servicebericht?', 'Sur quel ticket ou rapport d\'intervention ?'],
            'fsr.ask_note' => ['Cosa vuoi dettare sul ticket :ticket?', 'What do you want to dictate on ticket :ticket?', 'Was möchten Sie auf dem Ticket :ticket diktieren?', 'Que voulez-vous dicter sur le ticket :ticket ?'],
            'fsr.no_open_ticket' => ['Non trovo nessun ticket aperto per :query.', 'I cannot find an open ticket for :query.', 'Ich finde kein offenes Ticket für :query.', 'Je ne trouve aucun ticket ouvert pour :query.'],
            'fsr.ticket_ambiguous' => ['Ho trovato :count ticket aperti, tra cui :names. Quale intendi?', 'I found :count open tickets, among them :names. Which one do you mean?', 'Ich habe :count offene Tickets gefunden, darunter :names. Welches meinen Sie?', 'J\'ai trouvé :count tickets ouverts, dont :names. Lequel voulez-vous ?'],
            'fsr.note_added' => ['Nota tecnica aggiunta al ticket :ticket.', 'Technical note added to ticket :ticket.', 'Technische Notiz zum Ticket :ticket hinzugefügt.', 'Note technique ajoutée au ticket :ticket.'],
            'stock.ask_item' => ['Di quale articolo vuoi sapere la disponibilità?', 'Which item do you want the stock of?', 'Von welchem Artikel möchten Sie den Bestand wissen?', 'De quel article voulez-vous connaître le stock ?'],
            'stock.item_not_found' => ['Non trovo nessun articolo per :query.', 'I cannot find an item for :query.', 'Ich finde keinen Artikel für :query.', 'Je ne trouve aucun article pour :query.'],
            'stock.item_ambiguous' => ['Ho trovato :count articoli, tra cui :names. Quale intendi?', 'I found :count items, among them :names. Which one do you mean?', 'Ich habe :count Artikel gefunden, darunter :names. Welchen meinen Sie?', 'J\'ai trouvé :count articles, dont :names. Lequel voulez-vous ?'],
            'stock.none_available' => ['Di :item non c\'è disponibilità, con :reserved già riservati.', 'There is no stock available of :item, with :reserved already reserved.', 'Von :item ist nichts verfügbar, :reserved sind bereits reserviert.', 'Il n\'y a pas de stock disponible de :item, avec :reserved déjà réservés.'],
            'stock.available' => ['Di :item sono disponibili :quantity :uom.', ':quantity :uom of :item are available.', 'Von :item sind :quantity :uom verfügbar.', 'Il y a :quantity :uom de :item disponibles.'],
            'stock.available_at' => ['Di :item sono disponibili :quantity :uom, soprattutto nell\'ubicazione :location.', ':quantity :uom of :item are available, mostly in location :location.', 'Von :item sind :quantity :uom verfügbar, vor allem am Lagerplatz :location.', 'Il y a :quantity :uom de :item disponibles, surtout à l\'emplacement :location.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function warehouse(): array
    {
        return [
            'pick.none' => ['Non ci sono prelievi o operazioni da eseguire.', 'There are no picks or operations to run.', 'Es gibt keine Kommissionierungen oder Arbeitsgänge auszuführen.', 'Il n\'y a aucun prélèvement ni aucune opération à exécuter.'],
            'pick.next' => ['Vai all\'ubicazione :location. Preleva :quantity :uom di :item. Dimmi le cifre di controllo.', 'Go to location :location. Pick :quantity :uom of :item. Tell me the check digits.', 'Gehen Sie zum Lagerplatz :location. Entnehmen Sie :quantity :uom von :item. Nennen Sie mir die Prüfziffern.', 'Allez à l\'emplacement :location. Prélevez :quantity :uom de :item. Dites-moi les chiffres de contrôle.'],
            'pick.reprompt' => ['Dimmi le cifre di controllo e la quantità prelevata.', 'Tell me the check digits and the quantity picked.', 'Nennen Sie mir die Prüfziffern und die entnommene Menge.', 'Dites-moi les chiffres de contrôle et la quantité prélevée.'],
            'pick.confirmed' => ['Confermato, :quantity prelevati.', 'Confirmed, :quantity picked.', 'Bestätigt, :quantity entnommen.', 'Confirmé, :quantity prélevés.'],
            'pick.short_recorded' => ['Registrata la mancanza: prelevati solo :quantity.', 'Shortage recorded: only :quantity picked.', 'Fehlmenge erfasst: nur :quantity entnommen.', 'Manque enregistré : seulement :quantity prélevés.'],
            'pick.all_done' => ['Tutti i prelievi sono completati. Ottimo lavoro.', 'All picks are complete. Well done.', 'Alle Kommissionierungen sind abgeschlossen. Gut gemacht.', 'Tous les prélèvements sont terminés. Bon travail.'],
            'pick.check_digit_required' => ['Dimmi le cifre di controllo dell\'ubicazione :location per confermare.', 'Tell me the check digits of location :location to confirm.', 'Nennen Sie mir die Prüfziffern des Lagerplatzes :location zur Bestätigung.', 'Dites-moi les chiffres de contrôle de l\'emplacement :location pour confirmer.'],
            'pick.check_digit_wrong' => ['Le cifre di controllo non corrispondono. Controlla l\'etichetta dell\'ubicazione e riprova.', 'The check digits do not match. Check the location label and try again.', 'Die Prüfziffern stimmen nicht überein. Prüfen Sie das Etikett des Lagerplatzes und versuchen Sie es erneut.', 'Les chiffres de contrôle ne correspondent pas. Vérifiez l\'étiquette de l\'emplacement et réessayez.'],
            'pick.item_suffix_wrong' => ['Il codice articolo non corrisponde: devono finire con :suffix.', 'The item code does not match: it must end with :suffix.', 'Der Artikelcode stimmt nicht überein: Er muss auf :suffix enden.', 'Le code article ne correspond pas : il doit se terminer par :suffix.'],
            'pick.quantity_invalid' => ['La quantità non è valida. Ripetila.', 'The quantity is not valid. Say it again.', 'Die Menge ist ungültig. Sagen Sie sie noch einmal.', 'La quantité n\'est pas valide. Répétez-la.'],
            'pick.quantity_over' => ['La quantità supera quella richiesta di :requested. Ripetila.', 'The quantity is more than the :requested requested. Say it again.', 'Die Menge übersteigt die angeforderten :requested. Sagen Sie sie noch einmal.', 'La quantité dépasse les :requested demandés. Répétez-la.'],
            'pick.rejected' => ['Non ho potuto confermare: :reason', 'I could not confirm: :reason', 'Ich konnte nicht bestätigen: :reason', 'Je n\'ai pas pu confirmer : :reason'],
            'pick.mes_next' => ['Prossima operazione: ordine di produzione :order, :operation, quantità :quantity. Dimmi le cifre di controllo dell\'ordine.', 'Next operation: production order :order, :operation, quantity :quantity. Tell me the check digits of the order.', 'Nächster Arbeitsgang: Fertigungsauftrag :order, :operation, Menge :quantity. Nennen Sie mir die Prüfziffern des Auftrags.', 'Prochaine opération : ordre de fabrication :order, :operation, quantité :quantity. Dites-moi les chiffres de contrôle de l\'ordre.'],
            'pick.mes_confirmed' => ['Operazione :operation confermata con :quantity pezzi buoni.', 'Operation :operation confirmed with :quantity good pieces.', 'Arbeitsgang :operation mit :quantity Gutstücken bestätigt.', 'Opération :operation confirmée avec :quantity pièces bonnes.'],
        ];
    }
}
